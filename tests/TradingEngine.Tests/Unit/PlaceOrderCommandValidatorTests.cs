using FluentAssertions;
using TradingEngine.Application.Commands;
using TradingEngine.Application.Validators;
using Xunit;

namespace TradingEngine.Tests.Unit;

public class PlaceOrderCommandValidatorTests
{
    private readonly PlaceOrderCommandValidator _validator;

    public PlaceOrderCommandValidatorTests()
    {
        _validator = new PlaceOrderCommandValidator();
    }

    [Fact]
    public void Validate_WithValidCommand_ReturnsNoErrors()
    {
        // Arrange
        var command = new PlaceOrderCommand
        {
            UserId = "user123",
            Symbol = "BTCUSD",
            Side = "Buy",
            Price = 50000m,
            Quantity = 1.5m
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_WithInvalidUserId_ReturnsError(string userId)
    {
        // Arrange
        var command = new PlaceOrderCommand
        {
            UserId = userId,
            Symbol = "BTCUSD",
            Side = "Buy",
            Price = 50000m,
            Quantity = 1.5m
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "UserId");
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("btcusd")] // lowercase
    [InlineData("BTC-USD")] // contains hyphen
    [InlineData("TOOLONGSYMBOL")] // too long
    public void Validate_WithInvalidSymbol_ReturnsError(string symbol)
    {
        // Arrange
        var command = new PlaceOrderCommand
        {
            UserId = "user123",
            Symbol = symbol,
            Side = "Buy",
            Price = 50000m,
            Quantity = 1.5m
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Symbol");
    }

    [Theory]
    [InlineData("")]
    [InlineData("Invalid")]
    [InlineData("BUY")] // case matters initially
    public void Validate_WithInvalidSide_ReturnsError(string side)
    {
        // Arrange
        var command = new PlaceOrderCommand
        {
            UserId = "user123",
            Symbol = "BTCUSD",
            Side = side,
            Price = 50000m,
            Quantity = 1.5m
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Side");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    [InlineData(1_000_001)] // exceeds maximum
    public void Validate_WithInvalidPrice_ReturnsError(decimal price)
    {
        // Arrange
        var command = new PlaceOrderCommand
        {
            UserId = "user123",
            Symbol = "BTCUSD",
            Side = "Buy",
            Price = price,
            Quantity = 1.5m
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Price");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1_000_001)] // exceeds maximum
    public void Validate_WithInvalidQuantity_ReturnsError(decimal quantity)
    {
        // Arrange
        var command = new PlaceOrderCommand
        {
            UserId = "user123",
            Symbol = "BTCUSD",
            Side = "Buy",
            Price = 50000m,
            Quantity = quantity
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Quantity");
    }
}
