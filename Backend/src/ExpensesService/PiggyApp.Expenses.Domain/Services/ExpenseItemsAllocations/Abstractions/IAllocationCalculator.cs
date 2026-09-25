using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;

namespace PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations.Abstractions
{
    internal interface IAllocationCalculator<in TSplit> where TSplit : SplitDefinition
    {
        DomainResult<IReadOnlyList<CalculatedAllocation>> Calculate(
            AllocationContext context,
            TSplit split);
    }
}
