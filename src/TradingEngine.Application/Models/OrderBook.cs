using System.Collections.Concurrent;
using TradingEngine.Domain.Entities;
using TradingEngine.Domain.Enums;

namespace TradingEngine.Application.Models;

/// <summary>
/// Represents an in-memory order book for a specific trading symbol.
/// Maintains buy and sell orders sorted by price-time priority.
/// </summary>
public class OrderBook
{
    private readonly string _symbol;

    // Buy orders sorted by price (descending) then time (ascending)
    // Higher prices have priority
    private readonly SortedDictionary<decimal, Queue<Order>> _buyOrders = new(Comparer<decimal>.Create((a, b) => b.CompareTo(a)));

    // Sell orders sorted by price (ascending) then time (ascending)
    // Lower prices have priority
    private readonly SortedDictionary<decimal, Queue<Order>> _sellOrders = new();

    // Quick lookup by order ID
    private readonly ConcurrentDictionary<Guid, Order> _orderIndex = new();

    public OrderBook(string symbol)
    {
        _symbol = symbol;
    }

    /// <summary>
    /// Adds an order to the book
    /// </summary>
    public void AddOrder(Order order)
    {
        if (order.Symbol != _symbol)
            throw new InvalidOperationException($"Order symbol {order.Symbol} does not match order book symbol {_symbol}");

        var priceLevel = order.Side == OrderSide.Buy ? _buyOrders : _sellOrders;

        if (!priceLevel.ContainsKey(order.Price))
        {
            priceLevel[order.Price] = new Queue<Order>();
        }

        priceLevel[order.Price].Enqueue(order);
        _orderIndex[order.OrderId] = order;
    }

    /// <summary>
    /// Removes an order from the book by order ID
    /// </summary>
    public Order? RemoveOrder(Guid orderId)
    {
        if (!_orderIndex.TryRemove(orderId, out var order))
            return null;

        var priceLevel = order.Side == OrderSide.Buy ? _buyOrders : _sellOrders;

        if (priceLevel.TryGetValue(order.Price, out var queue))
        {
            // Create new queue without the removed order
            var newQueue = new Queue<Order>(queue.Where(o => o.OrderId != orderId));

            if (newQueue.Count > 0)
            {
                priceLevel[order.Price] = newQueue;
            }
            else
            {
                priceLevel.Remove(order.Price);
            }
        }

        return order;
    }

    /// <summary>
    /// Gets all buy orders sorted by price (descending) then time (ascending)
    /// </summary>
    public IEnumerable<Order> GetBuyOrders()
    {
        foreach (var priceLevel in _buyOrders)
        {
            foreach (var order in priceLevel.Value)
            {
                yield return order;
            }
        }
    }

    /// <summary>
    /// Gets all sell orders sorted by price (ascending) then time (ascending)
    /// </summary>
    public IEnumerable<Order> GetSellOrders()
    {
        foreach (var priceLevel in _sellOrders)
        {
            foreach (var order in priceLevel.Value)
            {
                yield return order;
            }
        }
    }

    /// <summary>
    /// Gets the best bid (highest buy price)
    /// </summary>
    public decimal? GetBestBid()
    {
        return _buyOrders.Keys.FirstOrDefault();
    }

    /// <summary>
    /// Gets the best ask (lowest sell price)
    /// </summary>
    public decimal? GetBestAsk()
    {
        return _sellOrders.Keys.FirstOrDefault();
    }

    /// <summary>
    /// Gets the total number of orders in the book
    /// </summary>
    public int Count => _orderIndex.Count;
}