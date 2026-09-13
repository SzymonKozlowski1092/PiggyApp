using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpenseItem
    {
        private readonly List<ExpenseItemAllocation> _allocations = [];

        public Guid Id { get; private set; }
        public Guid ExpenseId { get; private set; }

        public int Position { get; private set; } = 0;
        public ExpenseItemName Name { get; private set; } = default!;

        public decimal UnitCostOriginalCurrency { get; private set; }
        public Quantity Quantity { get; private set; } = default!;

        public decimal LineTotalOriginalCurrency { get; private set; }
        public decimal LineTotalThreadCurrency { get; private set; }

        public int SplitMethodId { get; private set; }

        public IReadOnlyCollection<ExpenseItemAllocation> Allocations => _allocations;

        private ExpenseItem() { }

        private ExpenseItem(
            Guid expenseId,
            ExpenseItemName name,
            decimal unitCostOriginalCurrency,
            Quantity quantity,
            AllocationContext allocationContext,
            int splitMethodId,
            int? position = 0)
        {
            Id = Guid.NewGuid();
            ExpenseId = expenseId;
            Position = position ?? 0;
            Name = name;
            UnitCostOriginalCurrency = unitCostOriginalCurrency;
            Quantity = quantity;
            LineTotalOriginalCurrency = allocationContext.TotalOriginalCurrency;
            LineTotalThreadCurrency = allocationContext.TotalThreadCurrency;
            SplitMethodId = splitMethodId;
        }

        internal static DomainResult<ExpenseItem> Create(
            Guid expenseId,
            string name,
            decimal unitCostOriginalCurrency,
            decimal quantity,
            decimal fxRateOriginalToThread,
            SplitDefinition split,
            AllocationPrecision allocationPrecision,
            int position = 0)
        {
            var validateResult = Validate(expenseId, 
                name, out var validatedName,
                quantity, out var validatedQuantity,
                unitCostOriginalCurrency, fxRateOriginalToThread, split, allocationPrecision, position);
            if (validateResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(validateResult.Error!);

            var contextResult = AllocationContext.Create(
                unitCostOriginalCurrency * validatedQuantity!.Value,
                (unitCostOriginalCurrency * fxRateOriginalToThread) * validatedQuantity!.Value,
                allocationPrecision);
            if (contextResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(contextResult.Error!);

            var item = new ExpenseItem(expenseId, validatedName!, unitCostOriginalCurrency, 
                validatedQuantity!, contextResult.Value!, split.SplitMethodId, position);

            var allocationsResult = ExpenseItemAllocation.CreateAllocations(item.Id, contextResult.Value!, split);
            if (allocationsResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(allocationsResult.Error!);

            item._allocations.AddRange(allocationsResult.Value!);
            return DomainResult<ExpenseItem>.Success(item);
        }

        private static DomainResult Validate(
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
