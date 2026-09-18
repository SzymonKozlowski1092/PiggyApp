using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItems;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.Services.Expense;
using PiggyApp.Expenses.Domain.Services.ExpenseItems;
using PiggyApp.Expenses.Domain.Services.ExpensePayers;
using PiggyApp.Expenses.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.ValueObjects.Expense;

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
        public int OriginalCurrencyPrecision { get; private set; }
        public int ThreadCurrencyPrecision { get; private set; }

        public FxRate FxRateOriginalToThread { get; private set; } = FxRate.Default;
        public Amount TotalOriginalCurrency { get; private set; } = Amount.Zero;
        public Amount TotalThreadCurrency { get; private set; } = Amount.Zero;

        public DateTimeOffset ExpenseDate { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        public Guid CreatedByThreadMemberId { get; private set; }
        public Guid ThreadId { get; private set; }

        public IReadOnlyCollection<ExpenseItem> Items => _items.AsReadOnly();

        public IReadOnlyCollection<ExpensePayer> Payers => _payers.AsReadOnly();

        private Expense() { }

        private Expense(ExpenseName name,
            CurrencySnapshot originalCurrency,
            CurrencySnapshot threadCurrency,
            FxRate fxRateOriginalToThread,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset createdAt)
        {
            Id = Guid.NewGuid();
            Name = name;
            OriginalCurrencyCode = originalCurrency.Code;
            ThreadCurrencyCode = threadCurrency.Code;
            OriginalCurrencyPrecision = originalCurrency.Precision;
            ThreadCurrencyPrecision = threadCurrency.Precision;

            FxRateOriginalToThread = fxRateOriginalToThread;

            ExpenseDate = expenseDate;
            CreatedAt = createdAt;
            UpdatedAt = createdAt;

            CreatedByThreadMemberId = createdByThreadMemberId;
            ThreadId = threadId;
        }

        public static DomainResult<Expense> Create(
            string name,
            CurrencySnapshot originalCurrency,
            CurrencySnapshot threadCurrency,
            decimal fxRateOriginalToThread,
            DateTimeOffset expenseDate,
            Guid createdByThreadMemberId,
            Guid threadId,
            DateTimeOffset? createdAt)
        {
            var now = createdAt.HasValue ? createdAt.Value : DateTimeOffset.UtcNow;

            var validationResult = ExpenseValidator.ValidateCreationData(
                name, out var validatedName,
                fxRateOriginalToThread, out var validatedFxRate,
                originalCurrency, threadCurrency, expenseDate, createdByThreadMemberId, threadId, now);

            if (validationResult.IsFailure)
                return DomainResult<Expense>.Failure(validationResult.Error!);

            return DomainResult<Expense>.Success(
                new Expense(
                    validatedName!,
                    originalCurrency,
                    threadCurrency,
                    validatedFxRate!,
                    expenseDate,
                    createdByThreadMemberId,
                    threadId,
                    now));
        }

        public DomainResult Update(
            string? name = null,
            IEnumerable<CreatePayer>? payers = null,
            IEnumerable<CreateExpenseItem>? items = null,
            DateTimeOffset? editedAt = null)
        {
            if (IsDeleted())
                return DomainResult.Failure(DomainErrors.Expense.Deleted());

            var now = editedAt.HasValue ? editedAt.Value : DateTimeOffset.UtcNow;
            if (now < CreatedAt || now < UpdatedAt)
                return DomainResult.Failure(DomainErrors.Expense.InvalidEditedAt());

            var candidateName = Name;
            if (name is not null)
            {
                var nameResult = ExpenseName.Create(name);
                if (nameResult.IsFailure)
                    return DomainResult.Failure(nameResult.Error!);

                candidateName = nameResult.Value!;
            }

            try
            {
                IReadOnlyList<ExpenseItem> candidateItems = _items;
                if (items is not null)
                {
                    var prepareItemsResult = ExpenseItemsFactory
                        .PrepareItems(items, new CreateExpenseItemContext(
                            Id, FxRateOriginalToThread, OriginalCurrencyPrecision, ThreadCurrencyPrecision));
                    if (prepareItemsResult.IsFailure)
                        return DomainResult.Failure(prepareItemsResult.Error!);

                    candidateItems = prepareItemsResult.Value!;
                }

                var originalTotalResult = Amount.Create(
                    candidateItems.Sum(item => item.LineTotalOriginalCurrency.Value), OriginalCurrencyPrecision);
                var threadTotalResult = Amount.Create(
                    candidateItems.Sum(item => item.LineTotalThreadCurrency.Value), ThreadCurrencyPrecision);
                if (originalTotalResult.IsFailure || threadTotalResult.IsFailure)
                    return DomainResult.Failure(DomainErrors.Expense.AmountsOutOfRange());

                var totalOriginalCurrency = originalTotalResult.Value!;
                var totalThreadCurrency = threadTotalResult.Value!;
                
                var payerInputs = payers ?? _payers.Select(payer => 
                    new CreatePayer(payer.ThreadMemberId, payer.AmountPaidOriginalCurrency.Value));
                
                var preparePayersResult = ExpensePayersFactory.PreparePayers(
                    payerInputs, 
                    new CreatePayerContext(Id, totalOriginalCurrency, totalThreadCurrency,
                        OriginalCurrencyPrecision, ThreadCurrencyPrecision));
                if (preparePayersResult.IsFailure)
                    return DomainResult.Failure(preparePayersResult.Error!);

                var existingPayers = _payers.ToDictionary(payer => payer.ThreadMemberId);
                var candidatePayers = preparePayersResult.Value!;
                var committedPayers = new List<ExpensePayer>(candidatePayers.Count);
                foreach (var candidate in candidatePayers)
                {
                    if (existingPayers.TryGetValue(candidate.ThreadMemberId, out var existing))
                    {
                        existing.ApplyAmounts(candidate);
                        committedPayers.Add(existing);
                    }
                    else
                    {
                        committedPayers.Add(candidate);
                    }
                }

                if (items is not null)
                {
                    _items.Clear();
                    _items.AddRange(candidateItems);
                }

                _payers.Clear();
                _payers.AddRange(committedPayers);

                Name = candidateName;
                TotalOriginalCurrency = totalOriginalCurrency;
                TotalThreadCurrency = totalThreadCurrency;
                
                Touch(now);

                return DomainResult.Success();
            }
            catch (OverflowException)
            {
                return DomainResult.Failure(DomainErrors.Expense.AmountsOutOfRange());
            }
        }

        public DomainResult Delete(DateTimeOffset? deletedAt = null)
        {
            if (DeletedAt.HasValue)
                return DomainResult.Failure(DomainErrors.Expense.AlreadyDeleted());

            var now = deletedAt ?? DateTimeOffset.UtcNow;
            if (now < CreatedAt || now < UpdatedAt)
                return DomainResult.Failure(DomainErrors.Expense.InvalidDeletedAt());

            DeletedAt = now;
            Touch(now);
            return DomainResult.Success();
        }

        private bool IsDeleted() => DeletedAt.HasValue;

        private void Touch(DateTimeOffset now) => UpdatedAt = now;
    }
}
