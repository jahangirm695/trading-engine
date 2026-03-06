using AutoMapper;
using TradingEngine.Application.DTOs;
using TradingEngine.Domain.Entities;

namespace TradingEngine.Application.Mappings;

/// <summary>
/// AutoMapper profile for mapping between domain entities and DTOs
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Side, opt => opt.MapFrom(src => src.Side.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Trade, TradeDto>();
    }
}
