using MediatR;
using Microsoft.AspNetCore.Mvc;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Queries;

namespace TradingEngine.Api.Controllers;

/// <summary>
/// API controller for querying order book state
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrderBookController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderBookController> _logger;

    public OrderBookController(IMediator mediator, ILogger<OrderBookController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get the current order book for a trading symbol
    /// </summary>
    /// <param name="symbol">Trading symbol (e.g., BTCUSD, ETHUSD)</param>
    /// <returns>Order book with buy and sell orders</returns>
    /// <response code="200">Order book retrieved successfully</response>
    [HttpGet("{symbol}")]
    [ProducesResponseType(typeof(OrderBookDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<OrderBookDto>> GetOrderBook(string symbol)
    {
        var query = new GetOrderBookQuery { Symbol = symbol };
        var orderBook = await _mediator.Send(query);

        _logger.LogDebug("Order book retrieved for {Symbol}", symbol);

        return Ok(orderBook);
    }
}
