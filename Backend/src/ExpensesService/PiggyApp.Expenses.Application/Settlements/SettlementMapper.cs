using AutoMapper;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.Settlements
{
    public sealed class SettlementMapper : Profile
    {
        public SettlementMapper()
        {
            CreateMap<Settlement, SettlementDetailsResponseDto>()
                .ForMember(dest => dest.CurrencyCode, opt => opt.MapFrom(src => src.ThreadCurrencyCode.Value))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.AmountThreadCurrency.Value));
        }
    }
}
