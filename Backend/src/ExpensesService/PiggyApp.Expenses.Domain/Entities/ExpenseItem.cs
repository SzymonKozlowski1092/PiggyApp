using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations;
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

        public static DomainResult<ExpenseItem> Create(
            Guid expenseId,
            string name,
            decimal unitCostOriginalCurrency,
            decimal quantity,
            decimal fxRateOriginalToThread,
            SplitDefinition split,
            AllocationPrecision allocationPrecision,
            int? position = 0)
        {
            if (expenseId == default)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.ExpenseItem.ExpenseIdRequired());

            if (position < 0)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.ExpenseItem.InvalidPosition());

            var createNameResult = ExpenseItemName.Create(name);
            if (createNameResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(createNameResult.Error!);

            if (unitCostOriginalCurrency <= 0)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.ExpenseItem.InvalidUnitCostOriginalCurrency());

            var createQuantityResult = Quantity.Create(quantity);
            if (createQuantityResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(createQuantityResult.Error!);

            if (fxRateOriginalToThread <= 0)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.ExpenseItem.InvalidFxRateOriginalToThread());

            if (split is null)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.Allocation.SplitRequired());

            if (split.SplitMethodId < 1)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.ExpenseItem.InvalidSplitMethodId());

            var contextResult = AllocationContext.Create(
                unitCostOriginalCurrency * createQuantityResult.Value!.Value,
                (unitCostOriginalCurrency * fxRateOriginalToThread) * createQuantityResult.Value!.Value,
                allocationPrecision);
            if (contextResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(contextResult.Error!);

            var item = new ExpenseItem(
                expenseId,
                createNameResult.Value!,
                unitCostOriginalCurrency,
                createQuantityResult.Value!,
                contextResult.Value!,
                split.SplitMethodId,
                position);

            var allocationsResult = ExpenseItemAllocation.CreateAllocations(item.Id, contextResult.Value!, split);
            if (allocationsResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(allocationsResult.Error!);

            item._allocations.AddRange(allocationsResult.Value!);
            return DomainResult<ExpenseItem>.Success(item);
        }
    }
}
