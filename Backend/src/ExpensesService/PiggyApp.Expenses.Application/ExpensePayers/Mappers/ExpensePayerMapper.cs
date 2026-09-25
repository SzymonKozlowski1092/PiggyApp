using AutoMapper;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpensePayers.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.Payers;

namespace PiggyApp.Expenses.Application.ExpensePayers.Mappers
{
    public sealed class ExpensePayerMapper : Profile
    {
        public ExpensePayerMapper()
        {
            CreateMap<ExpensePayer, ExpensePayerResponseDto>()
                .ForCtorParam(nameof(ExpensePayerResponseDto.AmountPaidOriginalCurrency), opt => opt.MapFrom(src => src.AmountPaidOriginalCurrency.Value))
                .ForCtorParam(nameof(ExpensePayerResponseDto.AmountPaidThreadCurrency), opt => opt.MapFrom(src => src.AmountPaidThreadCurrency.Value));

            CreateMap<UpdateExpensePayerRequestDto, CreatePayer>();
        }
    }
}
