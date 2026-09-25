using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Services.ExpenseItems;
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

        public Amount UnitCostOriginalCurrency { get; private set; } = default!;
        public Quantity Quantity { get; private set; } = default!;

        public Amount LineTotalOriginalCurrency { get; private set; } = default!;
        public Amount LineTotalThreadCurrency { get; private set; } = default!;

        public int SplitMethodId { get; private set; }
        public SplitMethod SplitMethod { get; private set; } = default!;

        public IReadOnlyCollection<ExpenseItemAllocation> Allocations => _allocations.AsReadOnly();

        private ExpenseItem() { }

        private ExpenseItem(
            Guid expenseId,
            ExpenseItemName name,
            Amount unitCostOriginalCurrency,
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
            var validateResult = ExpenseItemValidator.ValidateCreationData(expenseId, 
                name, out var validatedName,
                quantity, out var validatedQuantity,
                fxRateOriginalToThread, out var validatedFxRate,
                unitCostOriginalCurrency, out var validatedUnitCost,
                split, allocationPrecision, position);
            if (validateResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(validateResult.Error!);

            var contextResult = AllocationContext.Create(
                validatedUnitCost!.Value * validatedQuantity!.Value,
                (validatedUnitCost.Value * validatedFxRate!.Value) * validatedQuantity!.Value,
                allocationPrecision);
            if (contextResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(contextResult.Error!);

            var item = new ExpenseItem(expenseId, validatedName!, validatedUnitCost!,
                validatedQuantity!, contextResult.Value!, split.SplitMethodId, position);

            var allocationsResult = ExpenseItemAllocation.CreateAllocations(item.Id, contextResult.Value!, split);
            if (allocationsResult.IsFailure)
                return DomainResult<ExpenseItem>.Failure(allocationsResult.Error!);

            item._allocations.AddRange(allocationsResult.Value!);
            return DomainResult<ExpenseItem>.Success(item);
        }
    }
}
