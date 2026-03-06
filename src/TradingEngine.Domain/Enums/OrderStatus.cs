namespace TradingEngine.Domain.Enums;

/// <summary>
/// Represents the current status of an order in its lifecycle
/// </summary>
public enum OrderStatus
{
    Open = 1,
    PartiallyFilled = 2,
    Filled = 3,
    Cancelled = 4
}
