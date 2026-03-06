using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TradingEngine.Application.Interfaces;
using TradingEngine.Application.Services;
using TradingEngine.Domain.Entities;
using TradingEngine.Domain.Enums;
using Xunit;

namespace TradingEngine.Tests.Unit;

public class OrderMatchingEngineTests
{
    private readonly Mock<ILogger<OrderMatchingEngine>> _loggerMock;
    private readonly Mock<ITradeRepository> _tradeRepoMock;
    private readonly Mock<IOrderRepository> _orderRepoMock;
    private readonly OrderMatchingEngine _engine;

    public OrderMatchingEngineTests()
    {
        _loggerMock = new Mock<ILogger<OrderMatchingEngine>>();
        _tradeRepoMock = new Mock<ITradeRepository>();
        _orderRepoMock = new Mock<IOrderRepository>();
        
        _engine = new OrderMatchingEngine(
            _loggerMock.Object,
            _tradeRepoMock.Object,
            _orderRepoMock.Object);
    }

    [Fact]
    public async Task SubmitOrderAsync_WithNoMatchingOrders_AddsToOrderBook()
    {
        // Arrange
        var order = new Order("user1", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        var result = await _engine.SubmitOrderAsync(order);

        // Assert
        result.Status.Should().Be(OrderStatus.Open);
        result.RemainingQuantity.Should().Be(1m);
        
        var (buyOrders, sellOrders) = _engine.GetOrderBook("BTCUSD");
        buyOrders.Should().ContainSingle();
        buyOrders.First().OrderId.Should().Be(order.OrderId);
    }

    [Fact]
    public async Task SubmitOrderAsync_WithMatchingOrder_ExecutesTrade()
    {
        // Arrange
        var sellOrder = new Order("user1", "BTCUSD", OrderSide.Sell, 49000m, 1m);
        await _engine.SubmitOrderAsync(sellOrder);

        var buyOrder = new Order("user2", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        var result = await _engine.SubmitOrderAsync(buyOrder);

        // Assert
        result.Status.Should().Be(OrderStatus.Filled);
        result.RemainingQuantity.Should().Be(0);

        // Verify trade was persisted
        _tradeRepoMock.Verify(
            x => x.AddAsync(It.IsAny<Trade>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SubmitOrderAsync_WithPartialMatch_UpdatesQuantities()
    {
        // Arrange
        var sellOrder = new Order("user1", "BTCUSD", OrderSide.Sell, 49000m, 2m);
        await _engine.SubmitOrderAsync(sellOrder);

        var buyOrder = new Order("user2", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        var result = await _engine.SubmitOrderAsync(buyOrder);

        // Assert
        result.Status.Should().Be(OrderStatus.Filled);
        result.RemainingQuantity.Should().Be(0);

        var (_, sellOrders) = _engine.GetOrderBook("BTCUSD");
        sellOrders.Should().ContainSingle();
        sellOrders.First().RemainingQuantity.Should().Be(1m);
        sellOrders.First().Status.Should().Be(OrderStatus.PartiallyFilled);
    }

    [Fact]
    public async Task SubmitOrderAsync_WithMultipleMatches_ExecutesMultipleTrades()
    {
        // Arrange
        var sellOrder1 = new Order("user1", "BTCUSD", OrderSide.Sell, 49000m, 0.5m);
        var sellOrder2 = new Order("user2", "BTCUSD", OrderSide.Sell, 49500m, 0.5m);
        await _engine.SubmitOrderAsync(sellOrder1);
        await _engine.SubmitOrderAsync(sellOrder2);

        var buyOrder = new Order("user3", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        var result = await _engine.SubmitOrderAsync(buyOrder);

        // Assert
        result.Status.Should().Be(OrderStatus.Filled);
        result.RemainingQuantity.Should().Be(0);

        // Verify two trades were executed
        _tradeRepoMock.Verify(
            x => x.AddAsync(It.IsAny<Trade>(), It.IsAny<CancellationToken>()),
            Times.AtLeast(2));
    }

    [Fact]
    public async Task SubmitOrderAsync_RespectsPricePriority()
    {
        // Arrange - Place two sell orders at different prices
        var expensiveSellOrder = new Order("user1", "BTCUSD", OrderSide.Sell, 50000m, 1m);
        var cheapSellOrder = new Order("user2", "BTCUSD", OrderSide.Sell, 49000m, 1m);
        
        await _engine.SubmitOrderAsync(expensiveSellOrder);
        await _engine.SubmitOrderAsync(cheapSellOrder);

        var buyOrder = new Order("user3", "BTCUSD", OrderSide.Buy, 51000m, 0.5m);

        // Act
        await _engine.SubmitOrderAsync(buyOrder);

        // Assert - Cheap order should be matched first
        var (_, sellOrders) = _engine.GetOrderBook("BTCUSD");
        sellOrders.Should().Contain(o => o.Price == 50000m && o.RemainingQuantity == 1m);
        sellOrders.Should().Contain(o => o.Price == 49000m && o.RemainingQuantity == 0.5m);
    }

    [Fact]
    public async Task CancelOrderAsync_WithExistingOrder_RemovesFromBook()
    {
        // Arrange
        var order = new Order("user1", "BTCUSD", OrderSide.Buy, 50000m, 1m);
        await _engine.SubmitOrderAsync(order);

        // Act
        var result = await _engine.CancelOrderAsync(order.OrderId);

        // Assert
        result.Should().BeTrue();
        
        var (buyOrders, _) = _engine.GetOrderBook("BTCUSD");
        buyOrders.Should().BeEmpty();
    }

    [Fact]
    public async Task CancelOrderAsync_WithNonExistentOrder_ReturnsFalse()
    {
        // Act
        var result = await _engine.CancelOrderAsync(Guid.NewGuid());

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void GetOrderBook_WithNoOrders_ReturnsEmptyLists()
    {
        // Act
        var (buyOrders, sellOrders) = _engine.GetOrderBook("BTCUSD");

        // Assert
        buyOrders.Should().BeEmpty();
        sellOrders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrderBook_WithMultipleOrders_ReturnsSortedLists()
    {
        // Arrange
        var buy1 = new Order("user1", "BTCUSD", OrderSide.Buy, 50000m, 1m);
        var buy2 = new Order("user2", "BTCUSD", OrderSide.Buy, 51000m, 1m);
        var sell1 = new Order("user3", "BTCUSD", OrderSide.Sell, 52000m, 1m);
        var sell2 = new Order("user4", "BTCUSD", OrderSide.Sell, 51500m, 1m);

        await _engine.SubmitOrderAsync(buy1);
        await _engine.SubmitOrderAsync(buy2);
        await _engine.SubmitOrderAsync(sell1);
        await _engine.SubmitOrderAsync(sell2);

        // Act
        var (buyOrders, sellOrders) = _engine.GetOrderBook("BTCUSD");

        // Assert - Buy orders sorted by price descending
        buyOrders.Should().HaveCount(2);
        buyOrders.First().Price.Should().Be(51000m);
        buyOrders.Last().Price.Should().Be(50000m);

        // Sell orders sorted by price ascending
        sellOrders.Should().HaveCount(2);
        sellOrders.First().Price.Should().Be(51500m);
        sellOrders.Last().Price.Should().Be(52000m);
    }
}
