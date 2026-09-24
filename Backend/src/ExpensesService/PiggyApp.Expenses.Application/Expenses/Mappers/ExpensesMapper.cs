using AutoMapper;
using PiggyApp.Expenses.Application.Expenses.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models;

namespace PiggyApp.Expenses.Application.Expenses.Mappers
{
    public sealed class ExpensesMapper : Profile
    {
        public ExpensesMapper()
        {
            CreateMap<Expense, ExpenseDetailsResponseDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Value))
                .ForMember(dest => dest.OriginalCurrencyCode, opt => opt.MapFrom(src => src.OriginalCurrencyCode.Value))
                .ForMember(dest => dest.ThreadCurrencyCode, opt => opt.MapFrom(src => src.ThreadCurrencyCode.Value))
                .ForMember(dest => dest.TotalOriginalCurrency, opt => opt.MapFrom(src => src.TotalOriginalCurrency.Value))
                .ForMember(dest => dest.TotalThreadCurrency, opt => opt.MapFrom(src => src.TotalThreadCurrency.Value));

            CreateMap<ThreadMemberBalance, MemberBalanceResponseDto>();
        }
    }
}
