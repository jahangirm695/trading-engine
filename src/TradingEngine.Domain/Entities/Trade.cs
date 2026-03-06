namespace TradingEngine.Domain.Entities;

/// <summary>
/// Represents an executed trade between two orders.
/// A trade is immutable once created.
/// </summary>
public class Trade
{
    public Guid TradeId { get; private set; }
    public Guid BuyOrderId { get; private set; }
    public Guid SellOrderId { get; private set; }
    public string Symbol { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public decimal Quantity { get; private set; }
    public DateTime ExecutedAt { get; private set; }

    // Navigation properties
    public Order? BuyOrder { get; private set; }
    public Order? SellOrder { get; private set; }

    // EF Core constructor
    private Trade() { }

    public Trade(
        Guid buyOrderId,
        Guid sellOrderId,
        string symbol,
        decimal price,
        decimal quantity)
    {
        if (buyOrderId == Guid.Empty)
            throw new ArgumentException("BuyOrderId cannot be empty", nameof(buyOrderId));

        if (sellOrderId == Guid.Empty)
            throw new ArgumentException("SellOrderId cannot be empty", nameof(sellOrderId));

        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol cannot be empty", nameof(symbol));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(price));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        TradeId = Guid.NewGuid();
        BuyOrderId = buyOrderId;
        SellOrderId = sellOrderId;
        Symbol = symbol.ToUpperInvariant();
        Price = price;
        Quantity = quantity;
        ExecutedAt = DateTime.UtcNow;
    }
}
