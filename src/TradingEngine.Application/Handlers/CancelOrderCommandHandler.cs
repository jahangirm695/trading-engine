using MediatR;
using Microsoft.Extensions.Logging;
using TradingEngine.Application.Commands;
using TradingEngine.Application.Interfaces;

namespace TradingEngine.Application.Handlers;

/// <summary>
/// Handles the CancelOrderCommand
/// </summary>
public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, bool>
{
    private readonly IOrderMatchingEngine _matchingEngine;
    private readonly ILogger<CancelOrderCommandHandler> _logger;

    public CancelOrderCommandHandler(
        IOrderMatchingEngine matchingEngine,
        ILogger<CancelOrderCommandHandler> logger)
    {
        _matchingEngine = matchingEngine;
        _logger = logger;
    }

    public async Task<bool> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing CancelOrderCommand for order {OrderId} by user {UserId}",
            request.OrderId, request.UserId);

        var result = await _matchingEngine.CancelOrderAsync(request.OrderId, cancellationToken);

        if (result)
        {
            _logger.LogInformation("Order {OrderId} cancelled successfully", request.OrderId);
        }
        else
        {
            _logger.LogWarning("Failed to cancel order {OrderId}", request.OrderId);
        }

        return result;
    }
}
