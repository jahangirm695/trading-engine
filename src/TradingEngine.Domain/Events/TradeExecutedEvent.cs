using TradingEngine.Domain.Entities;

namespace TradingEngine.Domain.Events;

/// <summary>
/// Event raised when a trade is successfully executed
/// </summary>
public class TradeExecutedEvent : DomainEvent
{
    public Trade Trade { get; }

    public TradeExecutedEvent(Trade trade)
    {
        Trade = trade ?? throw new ArgumentNullException(nameof(trade));
    }
}
