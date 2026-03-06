using MediatR;
using Microsoft.AspNetCore.Mvc;
using TradingEngine.Api.Hubs;
using TradingEngine.Application.Commands;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Queries;

namespace TradingEngine.Api.Controllers;

/// <summary>
/// API controller for order management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMarketHubService _hubService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IMediator mediator,
        IMarketHubService hubService,
        ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _hubService = hubService;
        _logger = logger;
    }

    /// <summary>
    /// Place a new buy or sell order
    /// </summary>
    /// <param name="command">Order details</param>
    /// <returns>Created order with current status</returns>
    /// <response code="201">Order placed successfully</response>
    /// <response code="400">Invalid order parameters</response>
    [HttpPost("place")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> PlaceOrder([FromBody] PlaceOrderCommand command)
    {
        try
        {
            var order = await _mediator.Send(command);

            // Broadcast order placed event via SignalR
            await _hubService.BroadcastOrderPlacedAsync(order.Symbol, order);

            _logger.LogInformation(
                "Order placed: {OrderId} - {Side} {Quantity} {Symbol} @ {Price}",
                order.OrderId, order.Side, order.Quantity, order.Symbol, order.Price);

            return CreatedAtAction(
                nameof(PlaceOrder),
                new { id = order.OrderId },
                order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing order");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Cancel an existing order
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="userId">User ID for authorization</param>
    /// <returns>Success status</returns>
    /// <response code="200">Order cancelled successfully</response>
    /// <response code="404">Order not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelOrder(Guid id, [FromQuery] string userId)
    {
        var command = new CancelOrderCommand { OrderId = id, UserId = userId };
        var result = await _mediator.Send(command);

        if (result)
        {
            _logger.LogInformation("Order {OrderId} cancelled by user {UserId}", id, userId);
            return Ok(new { message = "Order cancelled successfully" });
        }

        return NotFound(new { error = "Order not found or already completed" });
    }
}
