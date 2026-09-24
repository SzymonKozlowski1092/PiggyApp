using AutoMapper;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Requests;
using PiggyApp.Expenses.Application.ExpenseItems.Dtos.Responses;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;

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

            CreateMap<UpdateExpenseItemRequest, CreateExpenseItem>()
                .ConstructUsing(src => new CreateExpenseItem(
                    src.Name,
                    src.UnitCostOriginalCurrency,
                    src.Quantity,
                    CreateSplitDefinition(src.SplitTypeId, src.AllocationThreadMemberIds),
                    src.Position));
        }

        private static SplitDefinition CreateSplitDefinition(int splitTypeId, List<Guid> members)
        {
            return splitTypeId switch
            {
                1 => new EqualSplit(members),
                _ => throw new ArgumentException(
                    nameof(splitTypeId),
                    $"Unsupported split type: {splitTypeId.ToString()}.")
            };
        }
    }
}
