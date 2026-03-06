using FluentValidation;
using TradingEngine.Application.Commands;

namespace TradingEngine.Application.Validators;

/// <summary>
/// Validator for PlaceOrderCommand to ensure orders meet business rules
/// </summary>
public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required");

        RuleFor(x => x.Symbol)
            .NotEmpty()
            .WithMessage("Symbol is required")
            .MaximumLength(10)
            .WithMessage("Symbol must not exceed 10 characters")
            .Matches("^[A-Z]+$")
            .WithMessage("Symbol must contain only uppercase letters");

        RuleFor(x => x.Side)
            .NotEmpty()
            .WithMessage("Side is required")
            .Must(side => side.Equals("Buy", StringComparison.OrdinalIgnoreCase) || 
                         side.Equals("Sell", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Side must be either 'Buy' or 'Sell'");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than zero")
            .LessThanOrEqualTo(1_000_000)
            .WithMessage("Price must not exceed 1,000,000");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero")
            .LessThanOrEqualTo(1_000_000)
            .WithMessage("Quantity must not exceed 1,000,000");
    }
}
