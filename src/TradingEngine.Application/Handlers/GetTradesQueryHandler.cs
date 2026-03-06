using AutoMapper;
using MediatR;
using TradingEngine.Application.DTOs;
using TradingEngine.Application.Interfaces;
using TradingEngine.Application.Queries;

namespace TradingEngine.Application.Handlers;

/// <summary>
/// Handles the GetTradesQuery by retrieving recent trades from the repository
/// </summary>
public class GetTradesQueryHandler : IRequestHandler<GetTradesQuery, List<TradeDto>>
{
    private readonly ITradeRepository _tradeRepository;
    private readonly IMapper _mapper;

    public GetTradesQueryHandler(
        ITradeRepository tradeRepository,
        IMapper mapper)
    {
        _tradeRepository = tradeRepository;
        _mapper = mapper;
    }

    public async Task<List<TradeDto>> Handle(GetTradesQuery request, CancellationToken cancellationToken)
    {
        var trades = await _tradeRepository.GetRecentTradesAsync(
            request.Symbol.ToUpperInvariant(),
            request.Limit,
            cancellationToken);

        return _mapper.Map<List<TradeDto>>(trades);
    }
}
