using AutoMapper;
using PiggyApp.Expenses.Application.ExpenseItemAllocations.Dtos;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.ExpenseItemAllocations.Mappers
{
    public sealed class ExpenseItemAllocationMapper : Profile
    {
        public ExpenseItemAllocationMapper()
        {
            CreateMap<ExpenseItemAllocation, ExpenseItemAllocationResponseDto>()
                .ForCtorParam(nameof(ExpenseItemAllocationResponseDto.AmountOwedThreadCurrency), opt => opt.MapFrom(src => src.AmountOwedThreadCurrency.Value))
                .ForCtorParam(nameof(ExpenseItemAllocationResponseDto.AmountOwedOriginalCurrency), opt => opt.MapFrom(src => src.AmountOwedOriginalCurrency.Value));
        }
    }
}
