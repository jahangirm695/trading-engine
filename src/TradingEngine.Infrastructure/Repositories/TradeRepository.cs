using Microsoft.EntityFrameworkCore;
using TradingEngine.Application.Interfaces;
using TradingEngine.Domain.Entities;
using TradingEngine.Infrastructure.Persistence;

namespace TradingEngine.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Trade persistence
/// </summary>
public class TradeRepository : ITradeRepository
{
    private readonly TradingDbContext _context;

    public TradeRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Trade trade, CancellationToken cancellationToken = default)
    {
        await _context.Trades.AddAsync(trade, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<Trade>> GetRecentTradesAsync(
        string symbol,
        int limit,
        CancellationToken cancellationToken = default)
    {
        return await _context.Trades
            .Where(t => t.Symbol == symbol.ToUpper())
            .OrderByDescending(t => t.ExecutedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Trade>> GetTradesInTimeRangeAsync(
        string symbol,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        return await _context.Trades
            .Where(t => t.Symbol == symbol.ToUpper() &&
                       t.ExecutedAt >= from &&
                       t.ExecutedAt <= to)
            .OrderByDescending(t => t.ExecutedAt)
            .ToListAsync(cancellationToken);
    }
}
