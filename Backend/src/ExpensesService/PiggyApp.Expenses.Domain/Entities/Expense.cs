using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.ValueObjects.Expense;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class Expense
    {
        private readonly List<ExpenseItem> _items = [];
        private readonly List<ExpensePayer> _payers = [];

        public Guid Id { get; private set; }
        public ExpenseName Name { get; private set; } = default!;

        public CurrencyCode OriginalCurrencyCode { get; private set; } = default!;
        public CurrencyCode ThreadCurrencyCode { get; private set; } = default!;

        public decimal FxRateOriginalToThread { get; private set; }
        public decimal TotalOriginalCurrency { get; private set; }
        public decimal TotalThreadCurrency { get; private set; }

        public DateTimeOffset ExpenseDate { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid CreatedByThreadMemberId { get; private set; }
        public Guid ThreadId { get; private set; }

        public IReadOnlyCollection<ExpenseItem> Items => _items;

        public IReadOnlyCollection<ExpensePayer> Payers => _payers;

        private Expense() { }

        private Expense(ExpenseName name,
            CurrencyCode orginalCurrencyCode,
            CurrencyCode threadCurrencyCode,
            decimal fxRateOriginalToThread,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset createdAt)
        {
            Id = Guid.NewGuid();
            Name = name;
            OriginalCurrencyCode = orginalCurrencyCode;
            ThreadCurrencyCode = threadCurrencyCode;

            FxRateOriginalToThread = fxRateOriginalToThread;

            ExpenseDate = expenseDate;
            CreatedAt = createdAt;
            UpdatedAt = createdAt;

            CreatedByThreadMemberId = createdByThreadMemberId;
            ThreadId = threadId;
        }

        public DomainResult<Expense> Create(
            string name,
            string orginalCurrencyCode,
            string threadCurrencyCode,
            decimal fxRateOriginalToThread,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset? createdAt)
        {
            var now = createdAt.HasValue ? createdAt.Value : DateTimeOffset.UtcNow;

            var createNameResult = ExpenseName.Create(name);
            if (createNameResult.IsFailure)
                return DomainResult<Expense>.Failure(createNameResult.Error!);

            var createOriginalCurrencyCodeResult = CurrencyCode.Create(orginalCurrencyCode);
            if (createOriginalCurrencyCodeResult.IsFailure)
                return DomainResult<Expense>.Failure(createOriginalCurrencyCodeResult.Error!);

            var createThreadCurrencyCodeResult = CurrencyCode.Create(threadCurrencyCode);
            if (createThreadCurrencyCodeResult.IsFailure)
                return DomainResult<Expense>.Failure(createThreadCurrencyCodeResult.Error!);

            if (fxRateOriginalToThread <= 0)
                return DomainResult<Expense>.Failure(DomainErrors.Expense.InvalidFxRate());

            if (expenseDate == default || expenseDate > now)
                return DomainResult<Expense>.Failure(DomainErrors.Expense.InvalidExpenseDate());

            if (createdByThreadMemberId == default)
                return DomainResult<Expense>.Failure(DomainErrors.Expense.CreatedByThreadMemberIdRequired());

            if (threadId == default)
                return DomainResult<Expense>.Failure(DomainErrors.Expense.ThreadIdRequired());

            return DomainResult<Expense>.Success(
                new Expense(
                    createNameResult.Value!,
                    createOriginalCurrencyCodeResult.Value!,
                    createThreadCurrencyCodeResult.Value!,
                    fxRateOriginalToThread,
                    expenseDate,
                    createdByThreadMemberId,
                    threadId,
                    now));
        }

        public DomainResult AddPayer(
            Guid threadMemberId, 
            decimal amountPaidOriginalCurrency,
            DateTimeOffset? addedAt)
        {
            if(_payers.Any(p => p.ThreadMemberId == threadMemberId))
                return DomainResult.Failure(DomainErrors.Expense.PayerAlreadyMember(threadMemberId));

            var createPayerResult = ExpensePayer.Create(Id, threadMemberId, amountPaidOriginalCurrency, FxRateOriginalToThread);
            if (createPayerResult.IsFailure)
                return DomainResult.Failure(createPayerResult.Error!);
            
            _payers.Add(createPayerResult.Value!);

            Touch(addedAt);

            return DomainResult.Success();
        }

        public DomainResult DeletePayer(Guid threadMemberId, DateTimeOffset? deletedAt)
        {
            var payerToDelete = _payers.FirstOrDefault(p => p.ThreadMemberId == threadMemberId);
            if (payerToDelete == null)
                return DomainResult.Failure(DomainErrors.Expense.PayerNotExists(threadMemberId));

            _payers.Remove(payerToDelete);

            Touch(deletedAt);

            return DomainResult.Success();
        }

        public DomainResult AddItem(
            string name,
            decimal unitCostOriginalCurrency,
            decimal quantity,
            SplitDefinition split,
            AllocationPrecision allocationPrecision,
            int? position = 0,
            DateTimeOffset? addedAt = null)
        {
            var createItemResult = ExpenseItem.Create(
                Id, name, unitCostOriginalCurrency, quantity, FxRateOriginalToThread,
                split, allocationPrecision, position);
            if(createItemResult.IsFailure)
                return DomainResult.Failure(createItemResult.Error!);

            _items.Add(createItemResult.Value!);

            Touch(addedAt);

            return DomainResult.Success();
        }

        public DomainResult DeleteItem(Guid expenseItemId, DateTimeOffset? deletedAt = null)
        {
            var itemToDelete = _items.FirstOrDefault(i => i.Id == expenseItemId);
            if (itemToDelete is null)
                return DomainResult.Failure(DomainErrors.Expense.ItemNotExists(expenseItemId));

            _items.Remove(itemToDelete);

            Touch(deletedAt);

            return DomainResult.Success();
        }

        public DomainResult Delete(DateTimeOffset? deletedAt = null)
        {
            if (DeletedAt.HasValue)
                return DomainResult.Failure(DomainErrors.Expense.AlreadyDeleted());
            
            DeletedAt = deletedAt.HasValue ? deletedAt.Value : DateTimeOffset.UtcNow;
            
            Touch(DeletedAt);

            return DomainResult.Success();
        }

        private void Touch(DateTimeOffset? now = null) => 
            UpdatedAt = now.HasValue ? now.Value : DateTimeOffset.UtcNow;
    }
}
