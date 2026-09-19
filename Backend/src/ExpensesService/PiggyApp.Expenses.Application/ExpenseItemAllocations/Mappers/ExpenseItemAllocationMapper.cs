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
                .ForMember(dest => dest.AmountOwedThreadCurrency, opt => opt.MapFrom(src => src.AmountOwedThreadCurrency.Value))
                .ForMember(dest => dest.AmountOwedOriginalCurrency, opt => opt.MapFrom(src => src.AmountOwedOriginalCurrency.Value));
        }
    }
}
