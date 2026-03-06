namespace TradingEngine.Application.DTOs;

/// <summary>
/// Data transfer object for trade information
/// </summary>
public class TradeDto
{
    public Guid TradeId { get; set; }
    public Guid BuyOrderId { get; set; }
    public Guid SellOrderId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
    public DateTime ExecutedAt { get; set; }
}
