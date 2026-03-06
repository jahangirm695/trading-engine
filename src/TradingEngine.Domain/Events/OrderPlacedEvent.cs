using TradingEngine.Domain.Entities;

namespace TradingEngine.Domain.Events;

/// <summary>
/// Event raised when a new order is placed in the system
/// </summary>
public class OrderPlacedEvent : DomainEvent
{
    public Order Order { get; }

    public OrderPlacedEvent(Order order)
    {
        Order = order ?? throw new ArgumentNullException(nameof(order));
    }
}
