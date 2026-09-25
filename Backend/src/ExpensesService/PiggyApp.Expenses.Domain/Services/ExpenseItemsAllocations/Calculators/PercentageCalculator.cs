using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations.Abstractions;

namespace PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations.Calculators
{
    internal sealed class PercentageCalculator : IAllocationCalculator<PercentageSplit>
    {
        public DomainResult<IReadOnlyList<CalculatedAllocation>> Calculate(
            AllocationContext context,
            PercentageSplit split)
        {
            return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                DomainErrors.Allocation.CalculatorNotImplemented(split.SplitMethodId));
        }
    }
}

