using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations;

namespace PiggyApp.Expenses.Domain.Services.ExpenseItems
{
    internal static class ExpenseItemValidator
    {
        public static DomainResult ValidateCreationData(
            Guid expenseId,
            string name, out ExpenseItemName? validatedName,
            decimal quantity, out Quantity? validatedQuantity,
            decimal unitCostOriginalCurrency,
            decimal fxRateOriginalToThread,
            SplitDefinition split,
            AllocationPrecision allocationPrecision,
            int position = 0)
        {
            validatedName = null;
            validatedQuantity = null;

            if (expenseId == default)
                return DomainResult.Failure(DomainErrors.ExpenseItem.ExpenseIdRequired());

            if (position < 0)
                return DomainResult.Failure(DomainErrors.ExpenseItem.InvalidPosition());

            var createNameResult = ExpenseItemName.Create(name);
            if (createNameResult.IsFailure)
                return DomainResult.Failure(createNameResult.Error!);
            validatedName = createNameResult.Value!;

            if (unitCostOriginalCurrency <= 0)
                return DomainResult.Failure(DomainErrors.ExpenseItem.InvalidUnitCostOriginalCurrency());

            var createQuantityResult = Quantity.Create(quantity);
            if (createQuantityResult.IsFailure)
                return DomainResult.Failure(createQuantityResult.Error!);
            validatedQuantity = createQuantityResult.Value!;

            if (fxRateOriginalToThread <= 0)
                return DomainResult.Failure(DomainErrors.ExpenseItem.InvalidFxRateOriginalToThread());

            if (split is null)
                return DomainResult.Failure(DomainErrors.Allocation.SplitRequired());

            if (split.SplitMethodId < 1)
                return DomainResult.Failure(DomainErrors.ExpenseItem.InvalidSplitMethodId());

            return DomainResult.Success();
        }
    }
}
