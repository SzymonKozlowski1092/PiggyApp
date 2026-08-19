using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;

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
            decimal fxRateOriginalToThread,
            int splitMethodId,
            int? position = 0)
        {
            Id = Guid.NewGuid();
            ExpenseId = expenseId;
            Position = position ?? 0;
            Name = name;
            UnitCostOriginalCurrency = unitCostOriginalCurrency;
            Quantity = quantity;
            LineTotalOriginalCurrency = unitCostOriginalCurrency * quantity.Value;
            LineTotalThreadCurrency = (unitCostOriginalCurrency * fxRateOriginalToThread) * quantity.Value;
            SplitMethodId = splitMethodId;
        }

        public static DomainResult<ExpenseItem> Create(
            Guid expenseId,
            string name,
            decimal unitCostOriginalCurrency,
            decimal quantity,
            decimal fxRateOriginalToThread,
            int splitMethodId,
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

            if (splitMethodId < 1)
                return DomainResult<ExpenseItem>.Failure(DomainErrors.ExpenseItem.InvalidSplitMethodId());

            return DomainResult<ExpenseItem>.Success(
                new ExpenseItem(
                    expenseId,
                    createNameResult.Value!,
                    unitCostOriginalCurrency,
                    createQuantityResult.Value!,
                    fxRateOriginalToThread,
                    splitMethodId,
                    position));
        }
    }
}
