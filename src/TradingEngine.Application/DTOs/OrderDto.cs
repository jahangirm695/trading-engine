using TradingEngine.Domain.Enums;

namespace TradingEngine.Application.DTOs;

/// <summary>
/// Data transfer object for order information
/// </summary>
public class OrderDto
{
    public Guid OrderId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string Side { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
