using Microsoft.AspNetCore.SignalR;

namespace TradingEngine.Api.Hubs;

/// <summary>
/// SignalR hub for real-time market updates.
/// Clients can subscribe to specific symbols to receive live order and trade updates.
/// </summary>
public class MarketHub : Hub
{
    /// <summary>
    /// Subscribe to updates for a specific trading symbol
    /// </summary>
    public async Task SubscribeToSymbol(string symbol)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, symbol.ToUpperInvariant());
        await Clients.Caller.SendAsync("Subscribed", symbol.ToUpperInvariant());
    }

    /// <summary>
    /// Unsubscribe from updates for a specific symbol
    /// </summary>
    public async Task UnsubscribeFromSymbol(string symbol)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, symbol.ToUpperInvariant());
        await Clients.Caller.SendAsync("Unsubscribed", symbol.ToUpperInvariant());
    }

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}

/// <summary>
/// Service for broadcasting market events to SignalR clients
/// </summary>
public interface IMarketHubService
{
    Task BroadcastOrderPlacedAsync(string symbol, object orderData);
    Task BroadcastOrderMatchedAsync(string symbol, object matchData);
    Task BroadcastTradeExecutedAsync(string symbol, object tradeData);
    Task BroadcastOrderBookUpdatedAsync(string symbol, object orderBookData);
}

public class MarketHubService : IMarketHubService
{
    private readonly IHubContext<MarketHub> _hubContext;

    public MarketHubService(IHubContext<MarketHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task BroadcastOrderPlacedAsync(string symbol, object orderData)
    {
        await _hubContext.Clients.Group(symbol).SendAsync("OrderPlaced", orderData);
    }

    public async Task BroadcastOrderMatchedAsync(string symbol, object matchData)
    {
        await _hubContext.Clients.Group(symbol).SendAsync("OrderMatched", matchData);
    }

    public async Task BroadcastTradeExecutedAsync(string symbol, object tradeData)
    {
        await _hubContext.Clients.Group(symbol).SendAsync("TradeExecuted", tradeData);
    }

    public async Task BroadcastOrderBookUpdatedAsync(string symbol, object orderBookData)
    {
        await _hubContext.Clients.Group(symbol).SendAsync("OrderBookUpdated", orderBookData);
    }
}
