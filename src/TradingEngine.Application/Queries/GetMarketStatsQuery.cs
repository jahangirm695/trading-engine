using MediatR;
using TradingEngine.Application.DTOs;

namespace TradingEngine.Application.Queries;

/// <summary>
/// Query to retrieve market statistics for a symbol
/// </summary>
public class GetMarketStatsQuery : IRequest<MarketStatsDto>
{
    public string Symbol { get; set; } = string.Empty;
}
