namespace TradingEngine.Application.DTOs;

/// <summary>
/// Data transfer object representing the current state of an order book
/// </summary>
public class OrderBookDto
{
    public string Symbol { get; set; } = string.Empty;
    public List<OrderDto> BuyOrders { get; set; } = new();
    public List<OrderDto> SellOrders { get; set; } = new();
    public DateTime Timestamp { get; set; }
}
