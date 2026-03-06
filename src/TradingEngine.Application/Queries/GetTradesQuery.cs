using MediatR;
using TradingEngine.Application.DTOs;

namespace TradingEngine.Application.Queries;

/// <summary>
/// Query to retrieve recent trades for a symbol
/// </summary>
public class GetTradesQuery : IRequest<List<TradeDto>>
{
    public string Symbol { get; set; } = string.Empty;
    public int Limit { get; set; } = 50;
}
