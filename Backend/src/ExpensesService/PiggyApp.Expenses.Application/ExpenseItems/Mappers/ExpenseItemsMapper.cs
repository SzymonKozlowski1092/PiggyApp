using AutoMapper;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.ExpenseItems.Mappers
{
    public sealed class ExpenseItemsMapper : Profile
    {
        public ExpenseItemsMapper()
        {
            CreateMap<ExpenseItem, ExpenseItemResponseDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Value))
                .ForMember(dest => dest.UnitCostOriginalCurrency, opt => opt.MapFrom(src => src.UnitCostOriginalCurrency.Value))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity.Value))
                .ForMember(dest => dest.LineTotalOriginalCurrency, opt => opt.MapFrom(src => src.LineTotalOriginalCurrency.Value))
                .ForMember(dest => dest.LineTotalThreadCurrency, opt => opt.MapFrom(src => src.LineTotalThreadCurrency.Value));
        }
    }
}
