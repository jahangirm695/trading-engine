using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using TradingEngine.Application.Commands;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Interfaces;
using TradingEngine.Domain.Entities;
using TradingEngine.Domain.Enums;

namespace TradingEngine.Application.Handlers;

/// <summary>
/// Handles the PlaceOrderCommand by submitting it to the matching engine
/// </summary>
public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, OrderDto>
{
    private readonly IOrderMatchingEngine _matchingEngine;
    private readonly IMapper _mapper;
    private readonly ILogger<PlaceOrderCommandHandler> _logger;

    public PlaceOrderCommandHandler(
        IOrderMatchingEngine matchingEngine,
        IMapper mapper,
        ILogger<PlaceOrderCommandHandler> logger)
    {
        _matchingEngine = matchingEngine;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<OrderDto> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing PlaceOrderCommand for user {UserId}: {Side} {Quantity} {Symbol} @ {Price}",
            request.UserId, request.Side, request.Quantity, request.Symbol, request.Price);

        // Parse order side
        var side = Enum.Parse<OrderSide>(request.Side, ignoreCase: true);

        // Create domain order
        var order = new Order(
            request.UserId,
            request.Symbol.ToUpperInvariant(),
            side,
            request.Price,
            request.Quantity);

        // Submit to matching engine
        var processedOrder = await _matchingEngine.SubmitOrderAsync(order, cancellationToken);

        // Map to DTO
        var orderDto = _mapper.Map<OrderDto>(processedOrder);

        _logger.LogInformation(
            "Order {OrderId} placed successfully with status {Status}",
            orderDto.OrderId, orderDto.Status);

        return orderDto;
    }
}
