using MediatR;
using TradingEngine.Application.DTOs;

namespace TradingEngine.Application.Commands;

/// <summary>
/// Command to place a new order in the trading system
/// </summary>
public class PlaceOrderCommand : IRequest<OrderDto>
{
    public string UserId { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string Side { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
}
