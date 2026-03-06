using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingEngine.Application.Interfaces;
using TradingEngine.Application.Models;
using TradingEngine.Domain.Entities;
using TradingEngine.Domain.Enums;

namespace TradingEngine.Application.Services;

/// <summary>
/// Core in-memory order matching engine.
/// Maintains order books per symbol and executes matching logic based on price-time priority.
/// Thread-safe implementation using concurrent collections and locking.
/// </summary>
public class OrderMatchingEngine : IOrderMatchingEngine
{
    private readonly ILogger<OrderMatchingEngine> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    // In-memory order books: Symbol -> OrderBook
    // Using ConcurrentDictionary for thread-safe access
    private readonly ConcurrentDictionary<string, OrderBook> _orderBooks = new();

    // Lock objects per symbol for atomic matching operations
    private readonly ConcurrentDictionary<string, object> _symbolLocks = new();

    public OrderMatchingEngine(
        ILogger<OrderMatchingEngine> logger,
        IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    /// <summary>
    /// Submits an order to the matching engine.
    /// The order is immediately matched against existing orders in the book.
    /// </summary>
    public async Task<Order> SubmitOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Submitting order {OrderId} - {Side} {Quantity} {Symbol} @ {Price}",
            order.OrderId, order.Side, order.Quantity, order.Symbol, order.Price);

        // Get or create order book for this symbol
        var orderBook = _orderBooks.GetOrAdd(order.Symbol, _ => new OrderBook(order.Symbol));
        var symbolLock = _symbolLocks.GetOrAdd(order.Symbol, _ => new object());

        // Lock to ensure atomic matching operation
        lock (symbolLock)
        {
            // Attempt to match the order
            var trades = MatchOrder(order, orderBook);

            // Persist order asynchronously (fire and forget for performance)
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
                    await orderRepository.AddAsync(order, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to persist order {OrderId}", order.OrderId);
                }
            }, cancellationToken);

            // Persist trades asynchronously
            foreach (var trade in trades)
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        using var scope = _serviceScopeFactory.CreateScope();
                        var tradeRepository = scope.ServiceProvider.GetRequiredService<ITradeRepository>();
                        await tradeRepository.AddAsync(trade, cancellationToken);
                        _logger.LogInformation(
                            "Trade executed: {TradeId} - {Quantity} {Symbol} @ {Price}",
                            trade.TradeId, trade.Quantity, trade.Symbol, trade.Price);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to persist trade {TradeId}", trade.TradeId);
                    }
                }, cancellationToken);
            }

            // If order is not fully filled, add it to the order book
            if (order.Status == OrderStatus.Open || order.Status == OrderStatus.PartiallyFilled)
            {
                orderBook.AddOrder(order);
                _logger.LogInformation(
                    "Order {OrderId} added to book with remaining quantity {RemainingQuantity}",
                    order.OrderId, order.RemainingQuantity);
            }
        }

        return order;
    }

    /// <summary>
    /// Cancels an order by removing it from the order book
    /// </summary>
    public async Task<bool> CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Attempting to cancel order {OrderId}", orderId);

        // Search all order books for the order
        foreach (var kvp in _orderBooks)
        {
            var symbolLock = _symbolLocks.GetOrAdd(kvp.Key, _ => new object());

            lock (symbolLock)
            {
                var removed = kvp.Value.RemoveOrder(orderId);
                if (removed != null)
                {
                    removed.Cancel();

                    // Persist cancellation asynchronously
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            using var scope = _serviceScopeFactory.CreateScope();
                            var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
                            await orderRepository.UpdateAsync(removed, cancellationToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to persist order cancellation {OrderId}", orderId);
                        }
                    }, cancellationToken);

                    _logger.LogInformation("Order {OrderId} cancelled successfully", orderId);
                    return true;
                }
            }
        }

        _logger.LogWarning("Order {OrderId} not found for cancellation", orderId);
        return false;
    }

    /// <summary>
    /// Gets the current order book snapshot for a symbol
    /// </summary>
    public (List<Order> BuyOrders, List<Order> SellOrders) GetOrderBook(string symbol)
    {
        if (_orderBooks.TryGetValue(symbol.ToUpperInvariant(), out var orderBook))
        {
            var symbolLock = _symbolLocks.GetOrAdd(symbol, _ => new object());
            lock (symbolLock)
            {
                return (
                    orderBook.GetBuyOrders().ToList(),
                    orderBook.GetSellOrders().ToList()
                );
            }
        }

        return (new List<Order>(), new List<Order>());
    }

    /// <summary>
    /// Gets all open orders for a symbol
    /// </summary>
    public List<Order> GetOpenOrders(string symbol)
    {
        var (buyOrders, sellOrders) = GetOrderBook(symbol);
        return buyOrders.Concat(sellOrders).ToList();
    }

    /// <summary>
    /// Core matching algorithm.
    /// Matches incoming order against opposite side of the book based on price-time priority.
    /// </summary>
    private List<Trade> MatchOrder(Order incomingOrder, OrderBook orderBook)
    {
        var trades = new List<Trade>();
        var oppositeOrders = incomingOrder.Side == OrderSide.Buy
            ? orderBook.GetSellOrders()
            : orderBook.GetBuyOrders();

        foreach (var existingOrder in oppositeOrders.ToList())
        {
            // Check if orders can match
            if (!incomingOrder.CanMatch(existingOrder))
                break; // Orders are sorted, so if this one doesn't match, neither will the rest

            if (incomingOrder.RemainingQuantity <= 0)
                break;

            // Calculate trade quantity (minimum of both remaining quantities)
            var tradeQuantity = Math.Min(incomingOrder.RemainingQuantity, existingOrder.RemainingQuantity);

            // Trade executes at the price of the existing order (maker price)
            var tradePrice = existingOrder.Price;

            // Create trade
            var trade = incomingOrder.Side == OrderSide.Buy
                ? new Trade(incomingOrder.OrderId, existingOrder.OrderId, incomingOrder.Symbol, tradePrice, tradeQuantity)
                : new Trade(existingOrder.OrderId, incomingOrder.OrderId, incomingOrder.Symbol, tradePrice, tradeQuantity);

            trades.Add(trade);

            // Update order quantities
            incomingOrder.Fill(tradeQuantity);
            existingOrder.Fill(tradeQuantity);

            // Remove filled order from book
            if (existingOrder.Status == OrderStatus.Filled)
            {
                orderBook.RemoveOrder(existingOrder.OrderId);

                // Persist order update asynchronously
                _ = Task.Run(async () =>
                {
                    try
                    {
                        using var scope = _serviceScopeFactory.CreateScope();
                        var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
                        await orderRepository.UpdateAsync(existingOrder);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to persist order update {OrderId}", existingOrder.OrderId);
                    }
                });
            }

            _logger.LogInformation(
                "Matched {Quantity} {Symbol} @ {Price} - Buy Order: {BuyOrderId}, Sell Order: {SellOrderId}",
                tradeQuantity, incomingOrder.Symbol, tradePrice,
                trade.BuyOrderId, trade.SellOrderId);
        }

        return trades;
    }
}