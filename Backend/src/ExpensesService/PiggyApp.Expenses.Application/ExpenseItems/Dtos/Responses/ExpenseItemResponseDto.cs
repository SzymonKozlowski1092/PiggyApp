using PiggyApp.Expenses.Application.ExpenseItemAllocations.Dtos;
using PiggyApp.Expenses.Application.SplitMethods.Dtos;

namespace PiggyApp.Expenses.Application.ExpenseItems.Dtos.Responses
{
    public sealed record ExpenseItemResponseDto(
        Guid Id,
        Guid ExpenseId,
        int Position,
        string Name,
        decimal UnitCostOriginalCurrency,
        decimal Quantity,
        decimal LineTotalOriginalCurrency,
        decimal LineTotalThreadCurrency,
        SplitMethodResponseDto SplitMethod,
        List<ExpenseItemAllocationResponseDto> Allocations);
}
