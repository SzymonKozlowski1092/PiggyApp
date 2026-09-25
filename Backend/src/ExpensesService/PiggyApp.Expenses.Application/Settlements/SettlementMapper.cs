using AutoMapper;
using PiggyApp.Expenses.Application.Settlements.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.Settlements
{
    public sealed class SettlementMapper : Profile
    {
        public SettlementMapper()
        {
            CreateMap<Settlement, SettlementResponseDto>()
                .ForCtorParam(nameof(SettlementResponseDto.CurrencyCode), opt => opt.MapFrom(src => src.ThreadCurrencyCode.Value))
                .ForCtorParam(nameof(SettlementResponseDto.Amount), opt => opt.MapFrom(src => src.AmountThreadCurrency.Value));
        }
    }
}
