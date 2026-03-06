using TradingEngine.Domain.Entities;

namespace TradingEngine.Application.Interfaces;

/// <summary>
/// Interface for the core order matching engine.
/// Handles order placement, matching logic, and trade execution.
/// </summary>
public interface IOrderMatchingEngine
{
    /// <summary>
    /// Submits an order to the matching engine and attempts to match it
    /// </summary>
    Task<Order> SubmitOrderAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels an existing order
    /// </summary>
    Task<bool> CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current order book for a symbol
    /// </summary>
    (List<Order> BuyOrders, List<Order> SellOrders) GetOrderBook(string symbol);

    /// <summary>
    /// Gets all open orders for a specific symbol
    /// </summary>
    List<Order> GetOpenOrders(string symbol);
}
