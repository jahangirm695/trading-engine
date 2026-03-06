# API Usage Examples

This document provides practical examples of interacting with the Trading Engine API.

## Base URL

```
Local Development: https://localhost:5001
Docker Compose: http://localhost:5000
Production: https://your-domain.com
```

## Examples Using cURL

### 1. Place a Buy Order

```bash
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "trader001",
    "symbol": "BTCUSD",
    "side": "Buy",
    "price": 50000.00,
    "quantity": 2.5
  }'
```

**Response:**
```json
{
  "orderId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "userId": "trader001",
  "symbol": "BTCUSD",
  "side": "Buy",
  "price": 50000.00,
  "quantity": 2.5,
  "remainingQuantity": 2.5,
  "status": "Open",
  "createdAt": "2024-01-15T14:30:00Z",
  "updatedAt": null
}
```

### 2. Place a Sell Order

```bash
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "trader002",
    "symbol": "BTCUSD",
    "side": "Sell",
    "price": 49500.00,
    "quantity": 1.0
  }'
```

### 3. Get Order Book

```bash
curl -X GET "https://localhost:5001/api/orderbook/BTCUSD"
```

**Response:**
```json
{
  "symbol": "BTCUSD",
  "buyOrders": [
    {
      "orderId": "...",
      "userId": "trader001",
      "symbol": "BTCUSD",
      "side": "Buy",
      "price": 50000.00,
      "quantity": 2.5,
      "remainingQuantity": 1.5,
      "status": "PartiallyFilled",
      "createdAt": "2024-01-15T14:30:00Z"
    }
  ],
  "sellOrders": [
    {
      "orderId": "...",
      "userId": "trader003",
      "symbol": "BTCUSD",
      "side": "Sell",
      "price": 50200.00,
      "quantity": 3.0,
      "remainingQuantity": 3.0,
      "status": "Open",
      "createdAt": "2024-01-15T14:32:00Z"
    }
  ],
  "timestamp": "2024-01-15T14:35:00Z"
}
```

### 4. Get Recent Trades

```bash
curl -X GET "https://localhost:5001/api/trades/BTCUSD?limit=10"
```

**Response:**
```json
[
  {
    "tradeId": "trade-123",
    "buyOrderId": "order-456",
    "sellOrderId": "order-789",
    "symbol": "BTCUSD",
    "price": 49500.00,
    "quantity": 1.0,
    "executedAt": "2024-01-15T14:31:00Z"
  }
]
```

### 5. Get Market Statistics

```bash
curl -X GET "https://localhost:5001/api/market/stats?symbol=BTCUSD"
```

**Response:**
```json
{
  "symbol": "BTCUSD",
  "lastPrice": 49500.00,
  "highPrice24h": 51200.00,
  "lowPrice24h": 48100.00,
  "volume24h": 156.8,
  "totalTrades24h": 1523,
  "bestBidPrice": 50000.00,
  "bestAskPrice": 50200.00,
  "timestamp": "2024-01-15T14:35:00Z"
}
```

### 6. Cancel an Order

```bash
curl -X DELETE "https://localhost:5001/api/orders/a1b2c3d4-e5f6-7890-abcd-ef1234567890?userId=trader001"
```

**Response:**
```json
{
  "message": "Order cancelled successfully"
}
```

## Examples Using C# HttpClient

### PlaceOrder

```csharp
using System.Net.Http.Json;

var client = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };

var request = new
{
    UserId = "trader001",
    Symbol = "BTCUSD",
    Side = "Buy",
    Price = 50000.00m,
    Quantity = 2.5m
};

var response = await client.PostAsJsonAsync("/api/orders/place", request);
var order = await response.Content.ReadFromJsonAsync<OrderDto>();

Console.WriteLine($"Order placed: {order.OrderId}, Status: {order.Status}");
```

### GetOrderBook

```csharp
var orderBook = await client.GetFromJsonAsync<OrderBookDto>("/api/orderbook/BTCUSD");

Console.WriteLine($"Symbol: {orderBook.Symbol}");
Console.WriteLine($"Buy Orders: {orderBook.BuyOrders.Count}");
Console.WriteLine($"Sell Orders: {orderBook.SellOrders.Count}");

if (orderBook.BuyOrders.Any())
{
    var bestBid = orderBook.BuyOrders.First();
    Console.WriteLine($"Best Bid: {bestBid.Price} x {bestBid.RemainingQuantity}");
}
```

## SignalR WebSocket Examples

### JavaScript Client

```javascript
// Install: npm install @microsoft/signalr

import * as signalR from "@microsoft/signalr";

// Create connection
const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:5001/hubs/market")
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Information)
    .build();

// Subscribe to events
connection.on("OrderPlaced", (order) => {
    console.log("New order placed:", order);
    updateOrderBook(order);
});

connection.on("TradeExecuted", (trade) => {
    console.log("Trade executed:", trade);
    updateTradeHistory(trade);
    updatePriceChart(trade.price);
});

connection.on("OrderBookUpdated", (orderBook) => {
    console.log("Order book updated:", orderBook);
    renderOrderBook(orderBook);
});

// Connect and subscribe
async function connectToMarket(symbol) {
    try {
        await connection.start();
        console.log("Connected to market hub");
        
        await connection.invoke("SubscribeToSymbol", symbol);
        console.log(`Subscribed to ${symbol}`);
    } catch (err) {
        console.error("Connection error:", err);
    }
}

// Start connection
connectToMarket("BTCUSD");

// Cleanup on page unload
window.addEventListener("beforeunload", async () => {
    await connection.stop();
});
```

### C# SignalR Client

```csharp
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:5001/hubs/market")
    .WithAutomaticReconnect()
    .Build();

// Subscribe to events
connection.On<OrderDto>("OrderPlaced", order =>
{
    Console.WriteLine($"Order placed: {order.OrderId} - {order.Side} {order.Quantity} @ {order.Price}");
});

connection.On<TradeDto>("TradeExecuted", trade =>
{
    Console.WriteLine($"Trade executed: {trade.Quantity} @ {trade.Price}");
});

// Connect
await connection.StartAsync();
Console.WriteLine("Connected to market hub");

// Subscribe to symbol
await connection.InvokeAsync("SubscribeToSymbol", "BTCUSD");
Console.WriteLine("Subscribed to BTCUSD");

// Keep connection alive
Console.ReadLine();

// Cleanup
await connection.StopAsync();
```

## Testing Scenarios

### Scenario 1: Simple Buy/Sell Match

```bash
# Step 1: Place a sell order
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "seller1",
    "symbol": "ETHUSD",
    "side": "Sell",
    "price": 3000.00,
    "quantity": 5.0
  }'

# Step 2: Place a matching buy order
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "buyer1",
    "symbol": "ETHUSD",
    "side": "Buy",
    "price": 3100.00,
    "quantity": 5.0
  }'

# Step 3: Verify trade was executed
curl -X GET "https://localhost:5001/api/trades/ETHUSD?limit=1"

# Expected: Trade at 3000.00 (seller's price) for 5.0 quantity
```

### Scenario 2: Partial Fill

```bash
# Step 1: Place large sell order
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "seller1",
    "symbol": "BTCUSD",
    "side": "Sell",
    "price": 50000.00,
    "quantity": 10.0
  }'

# Step 2: Place smaller buy order
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "buyer1",
    "symbol": "BTCUSD",
    "side": "Buy",
    "price": 50000.00,
    "quantity": 3.0
  }'

# Step 3: Check order book - sell order should show remainingQuantity: 7.0
curl -X GET "https://localhost:5001/api/orderbook/BTCUSD"
```

### Scenario 3: Multiple Matches

```bash
# Setup: Place multiple sell orders at different prices
curl -X POST "https://localhost:5001/api/orders/place" \
  -d '{"userId":"s1","symbol":"BTCUSD","side":"Sell","price":49000,"quantity":1.0}'

curl -X POST "https://localhost:5001/api/orders/place" \
  -d '{"userId":"s2","symbol":"BTCUSD","side":"Sell","price":49500,"quantity":1.5}'

curl -X POST "https://localhost:5001/api/orders/place" \
  -d '{"userId":"s3","symbol":"BTCUSD","side":"Sell","price":50000,"quantity":2.0}'

# Place buy order that matches multiple sells
curl -X POST "https://localhost:5001/api/orders/place" \
  -d '{"userId":"b1","symbol":"BTCUSD","side":"Buy","price":50000,"quantity":3.0}'

# Verify: Should create 2 trades (1.0 @ 49000, 1.5 @ 49500, 0.5 @ 50000)
curl -X GET "https://localhost:5001/api/trades/BTCUSD?limit=10"
```

## Error Handling Examples

### Invalid Order (Price <= 0)

```bash
curl -X POST "https://localhost:5001/api/orders/place" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "trader1",
    "symbol": "BTCUSD",
    "side": "Buy",
    "price": -100,
    "quantity": 1.0
  }'
```

**Response (400 Bad Request):**
```json
{
  "error": "Price must be greater than zero"
}
```

### Invalid Symbol Format

```bash
curl -X POST "https://localhost:5001/api/orders/place" \
  -d '{
    "userId": "trader1",
    "symbol": "btc-usd",
    "side": "Buy",
    "price": 50000,
    "quantity": 1.0
  }'
```

**Response (400 Bad Request):**
```json
{
  "error": "Symbol must contain only uppercase letters"
}
```

## Performance Testing

### Load Testing with Apache Bench

```bash
# Test order placement endpoint
ab -n 1000 -c 10 -p order.json -T application/json \
  https://localhost:5001/api/orders/place

# order.json contains:
# {"userId":"load-test","symbol":"BTCUSD","side":"Buy","price":50000,"quantity":1.0}
```

### Stress Testing with wrk

```bash
wrk -t4 -c100 -d30s --timeout 10s \
  https://localhost:5001/api/orderbook/BTCUSD
```

## Monitoring & Health Check

```bash
# Health check endpoint
curl -X GET "https://localhost:5001/api/market/health"
```

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2024-01-15T14:35:00Z",
  "version": "1.0.0"
}
```
