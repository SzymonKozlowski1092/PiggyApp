using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Entities;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations;

namespace PiggyApp.Expenses.Domain.Services.ExpenseItems
{
    internal static class ExpenseItemsFactory
    {
        internal static DomainResult<IReadOnlyList<ExpenseItem>> PrepareItems(
            IEnumerable<CreateExpenseItem> items,
            CreateExpenseItemContext context)
        {
            var inputs = items.ToArray();
            if (inputs.Any(item => item is null))
                return DomainResult<IReadOnlyList<ExpenseItem>>.Failure(DomainErrors.Expense.ItemRequired());

            var precisionResult = AllocationPrecision.Create(
                context.OriginalCurrencyPrecision, context.ThreadCurrencyPrecision);
            if (precisionResult.IsFailure)
                return DomainResult<IReadOnlyList<ExpenseItem>>.Failure(precisionResult.Error!);

            var candidates = new List<ExpenseItem>(inputs.Length);
            foreach (var item in NormalizePositions(inputs))
            {
                var itemResult = ExpenseItem.Create(
                    context.ExpenseId, item.Name, item.UnitCostOriginalCurrency, item.Quantity,
                    context.FxRateOriginalToThread.Value, item.Split, precisionResult.Value!, item.Position);
                if (itemResult.IsFailure)
                    return DomainResult<IReadOnlyList<ExpenseItem>>.Failure(itemResult.Error!);

                candidates.Add(itemResult.Value!);
            }

            return DomainResult<IReadOnlyList<ExpenseItem>>.Success(candidates);
        }

        private static CreateExpenseItem[] NormalizePositions(IEnumerable<CreateExpenseItem> items)
        {
            var source = items.ToArray();
            var counts = new int[source.Length];
            var result = new CreateExpenseItem[source.Length];

            foreach (var item in source)
            {
                if (item.Position >= 0 && item.Position < source.Length)
                    counts[item.Position]++;
            }

            var nextFree = 0;

            foreach (var item in source)
            {
                var position = item.Position;

                if (position < 0 ||
                    position >= source.Length ||
                    counts[position] != 1)
                {
                    while (counts[nextFree] == 1)
                        nextFree++;

                    position = nextFree++;
                }

                result[position] = item with { Position = position };
            }

            return result;
        }
    }
}
