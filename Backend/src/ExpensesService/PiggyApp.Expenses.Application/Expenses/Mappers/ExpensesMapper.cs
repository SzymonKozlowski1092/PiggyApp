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
                .ForCtorParam(nameof(ExpensePreviewResponseDto.Name), opt => opt.MapFrom(src => src.Name.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.OriginalCurrencyCode), opt => opt.MapFrom(src => src.OriginalCurrencyCode.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.FxRateOriginalToThread), opt => opt.MapFrom(src => src.FxRateOriginalToThread.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.TotalOriginalCurrency), opt => opt.MapFrom(src => src.TotalOriginalCurrency.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.TotalThreadCurrency), opt => opt.MapFrom(src => src.TotalThreadCurrency.Value));

            CreateMap<Expense, ExpensePreviewResponseDto>()
                .ForCtorParam(nameof(ExpensePreviewResponseDto.Name), opt => opt.MapFrom(src => src.Name.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.OriginalCurrencyCode), opt => opt.MapFrom(src => src.OriginalCurrencyCode.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.FxRateOriginalToThread), opt => opt.MapFrom(src => src.FxRateOriginalToThread.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.TotalOriginalCurrency), opt => opt.MapFrom(src => src.TotalOriginalCurrency.Value))
                .ForCtorParam(nameof(ExpensePreviewResponseDto.TotalThreadCurrency), opt => opt.MapFrom(src => src.TotalThreadCurrency.Value));

            CreateMap<ThreadMemberBalance, MemberBalanceResponseDto>();
        }
    }
}
