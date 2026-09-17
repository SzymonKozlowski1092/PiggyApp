using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.Payers;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpensePayer
    {
        public Guid ExpenseId { get; private set; }
        public Guid ThreadMemberId { get; private set; }

        public decimal AmountPaidOriginalCurrency { get; private set; }
        public decimal AmountPaidThreadCurrency { get; private set; }

        private ExpensePayer() { }

        private ExpensePayer(Guid expenseId, CreatePayer payer, decimal amountPaidThreadCurrency)
        {
            ExpenseId = expenseId;
            ThreadMemberId = payer.ThreadMemberId;
            AmountPaidOriginalCurrency = payer.AmountPaidOriginalCurrency;
            AmountPaidThreadCurrency = amountPaidThreadCurrency;
        }

        internal static DomainResult<ExpensePayer> Create(Guid expenseId, CreatePayer payer, decimal amountPaidThreadCurrency)
        {
            if (expenseId == default)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.ExpenseIdRequired());
            
            var validationResult = payer.Validate();
            if (!validationResult.IsSuccess)
                return DomainResult<ExpensePayer>.Failure(validationResult.Error!);

            if (amountPaidThreadCurrency < 0)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.InvalidThreadAmount());
            
            return DomainResult<ExpensePayer>.Success(
                new ExpensePayer(
                    expenseId,
                    payer,
                    amountPaidThreadCurrency));
        }

        internal void ApplyAmounts(ExpensePayer validatedPayer)
        {
            AmountPaidOriginalCurrency = validatedPayer.AmountPaidOriginalCurrency;
            AmountPaidThreadCurrency = validatedPayer.AmountPaidThreadCurrency;
        }
    }
}
