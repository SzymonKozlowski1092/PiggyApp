using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations.Calculators;

namespace PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations
{
    internal static class AllocationCalculatorDispatcher
    {
        public static DomainResult<IReadOnlyList<CalculatedAllocation>> Calculate(
            AllocationContext context,
            SplitDefinition split)
        {
            return split switch
            {
                EqualSplit equal => new EqualCalculator().Calculate(context, equal),
                PercentageSplit percentage => new PercentageCalculator().Calculate(context, percentage),
                WeightedSplit weighted => new WeightedCalculator().Calculate(context, weighted),
                ExactSplit exact => new ExactCalculator().Calculate(context, exact),
                _ => DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.UnsupportedSplit())
            };
        }
    }
}
