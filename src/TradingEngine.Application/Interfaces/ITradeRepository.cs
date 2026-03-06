using TradingEngine.Domain.Entities;

namespace TradingEngine.Application.Interfaces;

/// <summary>
/// Repository interface for persisting trades
/// </summary>
public interface ITradeRepository
{
    Task AddAsync(Trade trade, CancellationToken cancellationToken = default);
    Task<List<Trade>> GetRecentTradesAsync(string symbol, int limit, CancellationToken cancellationToken = default);
    Task<List<Trade>> GetTradesInTimeRangeAsync(string symbol, DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
