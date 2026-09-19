using AutoMapper;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.ExpensePayers.Mappers
{
    public sealed class ExpensePayerMapper : Profile
    {
        public ExpensePayerMapper()
        {
            CreateMap<ExpensePayer, ExpensePayerResponseDto>()
                .ForMember(dest => dest.AmountPaidOriginalCurrency, opt => opt.MapFrom(src => src.AmountPaidOriginalCurrency.Value))
                .ForMember(dest => dest.AmountPaidThreadCurrency, opt => opt.MapFrom(src => src.AmountPaidThreadCurrency.Value));
        }
    }
}
