using MediatR;
using TradingEngine.Application.DTOs;

namespace TradingEngine.Application.Queries;

/// <summary>
/// Query to retrieve the current order book for a symbol
/// </summary>
public class GetOrderBookQuery : IRequest<OrderBookDto>
{
    public string Symbol { get; set; } = string.Empty;
}
