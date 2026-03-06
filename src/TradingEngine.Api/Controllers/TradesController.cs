using MediatR;
using Microsoft.AspNetCore.Mvc;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Queries;

namespace TradingEngine.Api.Controllers;

/// <summary>
/// API controller for querying executed trades
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TradesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TradesController> _logger;

    public TradesController(IMediator mediator, ILogger<TradesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get recent trades for a trading symbol
    /// </summary>
    /// <param name="symbol">Trading symbol (e.g., BTCUSD, ETHUSD)</param>
    /// <param name="limit">Maximum number of trades to return (default: 50)</param>
    /// <returns>List of recent trades</returns>
    /// <response code="200">Trades retrieved successfully</response>
    [HttpGet("{symbol}")]
    [ProducesResponseType(typeof(List<TradeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TradeDto>>> GetTrades(string symbol, [FromQuery] int limit = 50)
    {
        var query = new GetTradesQuery { Symbol = symbol, Limit = limit };
        var trades = await _mediator.Send(query);

        _logger.LogDebug("Retrieved {Count} trades for {Symbol}", trades.Count, symbol);

        return Ok(trades);
    }
}
