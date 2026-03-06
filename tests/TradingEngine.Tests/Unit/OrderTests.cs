using FluentAssertions;
using TradingEngine.Domain.Entities;
using TradingEngine.Domain.Enums;
using Xunit;

namespace TradingEngine.Tests.Unit;

public class OrderTests
{
    [Fact]
    public void Constructor_WithValidParameters_CreatesOrder()
    {
        // Arrange & Act
        var order = new Order("user123", "BTCUSD", OrderSide.Buy, 50000m, 1.5m);

        // Assert
        order.OrderId.Should().NotBeEmpty();
        order.UserId.Should().Be("user123");
        order.Symbol.Should().Be("BTCUSD");
        order.Side.Should().Be(OrderSide.Buy);
        order.Price.Should().Be(50000m);
        order.Quantity.Should().Be(1.5m);
        order.RemainingQuantity.Should().Be(1.5m);
        order.Status.Should().Be(OrderStatus.Open);
        order.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("", "BTCUSD", OrderSide.Buy, 50000, 1.5)]
    [InlineData("user123", "", OrderSide.Buy, 50000, 1.5)]
    [InlineData("user123", "BTCUSD", OrderSide.Buy, 0, 1.5)]
    [InlineData("user123", "BTCUSD", OrderSide.Buy, -100, 1.5)]
    [InlineData("user123", "BTCUSD", OrderSide.Buy, 50000, 0)]
    [InlineData("user123", "BTCUSD", OrderSide.Buy, 50000, -1)]
    public void Constructor_WithInvalidParameters_ThrowsException(
        string userId, string symbol, OrderSide side, decimal price, decimal quantity)
    {
        // Act
        Action act = () => new Order(userId, symbol, side, price, quantity);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Fill_WithValidQuantity_UpdatesOrderCorrectly()
    {
        // Arrange
        var order = new Order("user123", "BTCUSD", OrderSide.Buy, 50000m, 2m);

        // Act
        order.Fill(0.5m);

        // Assert
        order.RemainingQuantity.Should().Be(1.5m);
        order.Status.Should().Be(OrderStatus.PartiallyFilled);
        order.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Fill_WithFullQuantity_MarksOrderAsFilled()
    {
        // Arrange
        var order = new Order("user123", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        order.Fill(1m);

        // Assert
        order.RemainingQuantity.Should().Be(0);
        order.Status.Should().Be(OrderStatus.Filled);
    }

    [Fact]
    public void Fill_WithQuantityExceedingRemaining_ThrowsException()
    {
        // Arrange
        var order = new Order("user123", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        Action act = () => order.Fill(1.5m);

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_OnOpenOrder_CancelsSuccessfully()
    {
        // Arrange
        var order = new Order("user123", "BTCUSD", OrderSide.Buy, 50000m, 1m);

        // Act
        order.Cancel();

        // Assert
        order.Status.Should().Be(OrderStatus.Cancelled);
        order.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Cancel_OnFilledOrder_ThrowsException()
    {
        // Arrange
        var order = new Order("user123", "BTCUSD", OrderSide.Buy, 50000m, 1m);
        order.Fill(1m);

        // Act
        Action act = () => order.Cancel();

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void CanMatch_WithMatchingBuyAndSellOrders_ReturnsTrue()
    {
        // Arrange
        var buyOrder = new Order("user1", "BTCUSD", OrderSide.Buy, 50000m, 1m);
        var sellOrder = new Order("user2", "BTCUSD", OrderSide.Sell, 49000m, 1m);

        // Act
        var canMatch = buyOrder.CanMatch(sellOrder);

        // Assert
        canMatch.Should().BeTrue();
    }

    [Fact]
    public void CanMatch_WithNonMatchingPrices_ReturnsFalse()
    {
        // Arrange
        var buyOrder = new Order("user1", "BTCUSD", OrderSide.Buy, 48000m, 1m);
        var sellOrder = new Order("user2", "BTCUSD", OrderSide.Sell, 49000m, 1m);

        // Act
        var canMatch = buyOrder.CanMatch(sellOrder);

        // Assert
        canMatch.Should().BeFalse();
    }

    [Fact]
    public void CanMatch_WithDifferentSymbols_ReturnsFalse()
    {
        // Arrange
        var buyOrder = new Order("user1", "BTCUSD", OrderSide.Buy, 50000m, 1m);
        var sellOrder = new Order("user2", "ETHUSD", OrderSide.Sell, 40000m, 1m);

        // Act
        var canMatch = buyOrder.CanMatch(sellOrder);

        // Assert
        canMatch.Should().BeFalse();
    }

    [Fact]
    public void CanMatch_WithSameSide_ReturnsFalse()
    {
        // Arrange
        var buyOrder1 = new Order("user1", "BTCUSD", OrderSide.Buy, 50000m, 1m);
        var buyOrder2 = new Order("user2", "BTCUSD", OrderSide.Buy, 51000m, 1m);

        // Act
        var canMatch = buyOrder1.CanMatch(buyOrder2);

        // Assert
        canMatch.Should().BeFalse();
    }
}
