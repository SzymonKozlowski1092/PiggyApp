using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.Payers;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpensePayer
    {
        public Guid ExpenseId { get; private set; }
        public Guid ThreadMemberId { get; private set; }

        public Amount AmountPaidOriginalCurrency { get; private set; } = Amount.Zero;
        public Amount AmountPaidThreadCurrency { get; private set; } = Amount.Zero;

        private ExpensePayer() { }

        private ExpensePayer(
            Guid expenseId, Guid threadMemberId, Amount amountPaidOriginalCurrency, Amount amountPaidThreadCurrency)
        {
            ExpenseId = expenseId;
            ThreadMemberId = threadMemberId;
            AmountPaidOriginalCurrency = amountPaidOriginalCurrency;
            AmountPaidThreadCurrency = amountPaidThreadCurrency;
        }

        internal static DomainResult<ExpensePayer> Create(
            Guid expenseId, CreatePayer payer, decimal amountPaidThreadCurrency,
            int originalCurrencyPrecision, int threadCurrencyPrecision)
        {
            if (expenseId == default)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.ExpenseIdRequired());
            
            var validationResult = payer.Validate(originalCurrencyPrecision);
            if (!validationResult.IsSuccess)
                return DomainResult<ExpensePayer>.Failure(validationResult.Error!);

            var threadAmountResult = Amount.Create(amountPaidThreadCurrency, threadCurrencyPrecision);
            if (threadAmountResult.IsFailure)
            {
                var error = threadAmountResult.Error!;
                return DomainResult<ExpensePayer>.Failure(error.Code switch
                {
                    "Amount.InvalidPrecision" => DomainErrors.CurrencySnapshot.InvalidPrecision(),
                    "Amount.OutOfRange" => DomainErrors.ExpensePayer.ThreadAmountOutOfRange(),
                    _ => error
                });
            }
            
            return DomainResult<ExpensePayer>.Success(
                new ExpensePayer(
                    expenseId,
                    payer.ThreadMemberId,
                    validationResult.Value!,
                    threadAmountResult.Value!));
        }

        internal void ApplyAmounts(ExpensePayer validatedPayer)
        {
            AmountPaidOriginalCurrency = validatedPayer.AmountPaidOriginalCurrency;
            AmountPaidThreadCurrency = validatedPayer.AmountPaidThreadCurrency;
        }
    }
}
