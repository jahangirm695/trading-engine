using MediatR;
using Microsoft.AspNetCore.Mvc;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Queries;

namespace TradingEngine.Api.Controllers;

/// <summary>
/// API controller for market data and statistics
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MarketController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<MarketController> _logger;

    public MarketController(IMediator mediator, ILogger<MarketController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get market statistics for a trading symbol
    /// </summary>
    /// <param name="symbol">Trading symbol (e.g., BTCUSD, ETHUSD)</param>
    /// <returns>Market statistics including 24h volume, high/low prices, and best bid/ask</returns>
    /// <response code="200">Statistics retrieved successfully</response>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(MarketStatsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MarketStatsDto>> GetMarketStats([FromQuery] string symbol)
    {
        var query = new GetMarketStatsQuery { Symbol = symbol };
        var stats = await _mediator.Send(query);

        _logger.LogDebug("Market stats retrieved for {Symbol}", symbol);

        return Ok(stats);
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }
}
