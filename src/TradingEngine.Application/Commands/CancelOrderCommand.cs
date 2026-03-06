using MediatR;

namespace TradingEngine.Application.Commands;

/// <summary>
/// Command to cancel an existing order
/// </summary>
public class CancelOrderCommand : IRequest<bool>
{
    public Guid OrderId { get; set; }
    public string UserId { get; set; } = string.Empty;
}
