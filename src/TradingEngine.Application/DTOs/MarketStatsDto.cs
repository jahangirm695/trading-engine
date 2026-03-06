namespace TradingEngine.Application.DTOs;

/// <summary>
/// Market statistics for a trading symbol
/// </summary>
public class MarketStatsDto
{
    public string Symbol { get; set; } = string.Empty;
    public decimal? LastPrice { get; set; }
    public decimal? HighPrice24h { get; set; }
    public decimal? LowPrice24h { get; set; }
    public decimal Volume24h { get; set; }
    public int TotalTrades24h { get; set; }
    public decimal? BestBidPrice { get; set; }
    public decimal? BestAskPrice { get; set; }
    public DateTime Timestamp { get; set; }
}
