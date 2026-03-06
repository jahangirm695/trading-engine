using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Interfaces;
using TradingEngine.Application.Queries;
using TradingEngine.Domain.Enums;

namespace TradingEngine.Application.Handlers;

/// <summary>
/// Handles the GetOrderBookQuery by retrieving the current order book state
/// </summary>
public class GetOrderBookQueryHandler : IRequestHandler<GetOrderBookQuery, OrderBookDto>
{
    private readonly IOrderMatchingEngine _matchingEngine;
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetOrderBookQueryHandler> _logger;

    public GetOrderBookQueryHandler(
        IOrderMatchingEngine matchingEngine,
        IOrderRepository orderRepository,
        IMapper mapper,
        ILogger<GetOrderBookQueryHandler> logger)
    {
        _matchingEngine = matchingEngine;
        _orderRepository = orderRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<OrderBookDto> Handle(GetOrderBookQuery request, CancellationToken cancellationToken)
    {
        var symbol = request.Symbol.ToUpperInvariant();

        _logger.LogInformation("Getting order book for symbol: {Symbol}", symbol);

        // Get in-memory order book (only contains open/partially filled orders)
        var (buyOrders, sellOrders) = _matchingEngine.GetOrderBook(symbol);

        _logger.LogInformation("In-memory order book: {BuyCount} buy orders, {SellCount} sell orders",
            buyOrders.Count, sellOrders.Count);

        // If order book is empty, try to load from database
        if (!buyOrders.Any() && !sellOrders.Any())
        {
            _logger.LogInformation("In-memory order book is empty, querying database...");

            var dbOrders = await _orderRepository.GetBySymbolAsync(symbol, cancellationToken);

            _logger.LogInformation("Database returned {Count} orders", dbOrders.Count);

            // FOR DEBUGGING: Show ALL orders (remove this filter later)
            buyOrders = dbOrders
                .Where(o => o.Side == OrderSide.Buy)
                .OrderByDescending(o => o.Price)
                .ThenBy(o => o.CreatedAt)
                .ToList();

            sellOrders = dbOrders
                .Where(o => o.Side == OrderSide.Sell)
                .OrderBy(o => o.Price)
                .ThenBy(o => o.CreatedAt)
                .ToList();

            // ORIGINAL CODE (only open/partially filled):
            // buyOrders = dbOrders
            //     .Where(o => (o.Status == OrderStatus.Open || o.Status == OrderStatus.PartiallyFilled)
            //                 && o.Side == OrderSide.Buy)
            //     .OrderByDescending(o => o.Price)
            //     .ThenBy(o => o.CreatedAt)
            //     .ToList();

            // sellOrders = dbOrders
            //     .Where(o => (o.Status == OrderStatus.Open || o.Status == OrderStatus.PartiallyFilled)
            //                 && o.Side == OrderSide.Sell)
            //     .OrderBy(o => o.Price)
            //     .ThenBy(o => o.CreatedAt)
            //     .ToList();

            _logger.LogInformation("After filtering: {BuyCount} buy orders, {SellCount} sell orders",
                buyOrders.Count, sellOrders.Count);
        }

        var orderBookDto = new OrderBookDto
        {
            Symbol = symbol,
            BuyOrders = _mapper.Map<List<OrderDto>>(buyOrders),
            SellOrders = _mapper.Map<List<OrderDto>>(sellOrders),
            Timestamp = DateTime.UtcNow
        };

        return orderBookDto;
    }
}