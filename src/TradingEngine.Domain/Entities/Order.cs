using TradingEngine.Domain.Enums;

namespace TradingEngine.Domain.Entities;

/// <summary>
/// Represents a trading order in the system.
/// Orders are immutable once created, with only status and remaining quantity being mutable.
/// </summary>
public class Order
{
    public Guid OrderId { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Symbol { get; private set; } = string.Empty;
    public OrderSide Side { get; private set; }
    public decimal Price { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal RemainingQuantity { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // EF Core constructor
    private Order() { }

    public Order(
        string userId,
        string symbol,
        OrderSide side,
        decimal price,
        decimal quantity)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol cannot be empty", nameof(symbol));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(price));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        OrderId = Guid.NewGuid();
        UserId = userId;
        Symbol = symbol.ToUpperInvariant();
        Side = side;
        Price = price;
        Quantity = quantity;
        RemainingQuantity = quantity;
        Status = OrderStatus.Open;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reduces the remaining quantity when an order is partially or fully filled
    /// </summary>
    public void Fill(decimal filledQuantity)
    {
        if (filledQuantity <= 0)
            throw new ArgumentException("Filled quantity must be greater than zero", nameof(filledQuantity));

        if (filledQuantity > RemainingQuantity)
            throw new InvalidOperationException("Cannot fill more than remaining quantity");

        RemainingQuantity -= filledQuantity;
        UpdatedAt = DateTime.UtcNow;

        if (RemainingQuantity == 0)
        {
            Status = OrderStatus.Filled;
        }
        else if (RemainingQuantity < Quantity)
        {
            Status = OrderStatus.PartiallyFilled;
        }
    }

    /// <summary>
    /// Cancels an open order
    /// </summary>
    public void Cancel()
    {
        if (Status == OrderStatus.Filled)
            throw new InvalidOperationException("Cannot cancel a filled order");

        Status = OrderStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Determines if this order can match with another order
    /// </summary>
    public bool CanMatch(Order other)
    {
        // Orders must be for the same symbol
        if (Symbol != other.Symbol)
            return false;

        // Orders must be on opposite sides
        if (Side == other.Side)
            return false;

        // Both orders must be open or partially filled
        if (Status == OrderStatus.Filled || Status == OrderStatus.Cancelled)
            return false;

        if (other.Status == OrderStatus.Filled || other.Status == OrderStatus.Cancelled)
            return false;

        // Price matching logic
        if (Side == OrderSide.Buy)
        {
            // Buy order matches if buy price >= sell price
            return Price >= other.Price;
        }
        else
        {
            // Sell order matches if sell price <= buy price
            return Price <= other.Price;
        }
    }
}
