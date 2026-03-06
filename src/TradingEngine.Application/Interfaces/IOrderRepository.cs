using TradingEngine.Domain.Entities;

namespace TradingEngine.Application.Interfaces;

/// <summary>
/// Repository interface for persisting orders
/// </summary>
public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<List<Order>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<Order>> GetBySymbolAsync(string symbol, CancellationToken cancellationToken = default);
}