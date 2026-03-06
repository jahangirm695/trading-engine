using MediatR;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Interfaces;
using TradingEngine.Application.Queries;

namespace TradingEngine.Application.Handlers;

/// <summary>
/// Handles the GetMarketStatsQuery by calculating statistics from recent trades and order book
/// </summary>
public class GetMarketStatsQueryHandler : IRequestHandler<GetMarketStatsQuery, MarketStatsDto>
{
    private readonly ITradeRepository _tradeRepository;
    private readonly IOrderMatchingEngine _matchingEngine;

    public GetMarketStatsQueryHandler(
        ITradeRepository tradeRepository,
        IOrderMatchingEngine matchingEngine)
    {
        _tradeRepository = tradeRepository;
        _matchingEngine = matchingEngine;
    }

    public async Task<MarketStatsDto> Handle(GetMarketStatsQuery request, CancellationToken cancellationToken)
    {
        var symbol = request.Symbol.ToUpperInvariant();
        var twentyFourHoursAgo = DateTime.UtcNow.AddHours(-24);

        // Get trades from last 24 hours
        var trades = await _tradeRepository.GetTradesInTimeRangeAsync(
            symbol,
            twentyFourHoursAgo,
            DateTime.UtcNow,
            cancellationToken);

        // Get current order book for best bid/ask
        var (buyOrders, sellOrders) = _matchingEngine.GetOrderBook(symbol);

        var stats = new MarketStatsDto
        {
            Symbol = symbol,
            Timestamp = DateTime.UtcNow
        };

        if (trades.Any())
        {
            stats.LastPrice = trades.First().Price;
            stats.HighPrice24h = trades.Max(t => t.Price);
            stats.LowPrice24h = trades.Min(t => t.Price);
            stats.Volume24h = trades.Sum(t => t.Quantity);
            stats.TotalTrades24h = trades.Count;
        }

        if (buyOrders.Any())
        {
            stats.BestBidPrice = buyOrders.First().Price;
        }

        if (sellOrders.Any())
        {
            stats.BestAskPrice = sellOrders.First().Price;
        }

        return stats;
    }
}
