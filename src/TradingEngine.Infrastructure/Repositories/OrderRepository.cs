using Microsoft.EntityFrameworkCore;
using TradingEngine.Application.Interfaces;
using TradingEngine.Domain.Entities;
using TradingEngine.Infrastructure.Persistence;

namespace TradingEngine.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Order persistence
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly TradingDbContext _context;

    public OrderRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
    }

    public async Task<List<Order>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Order>> GetBySymbolAsync(string symbol, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Where(o => o.Symbol == symbol)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}