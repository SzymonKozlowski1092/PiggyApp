using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpensePayer
    {
        public Guid ExpenseId { get; private set; }
        public Guid ThreadMemberId { get; private set; }

        public decimal AmountPaidOriginalCurrency { get; private set; }
        public decimal AmountPaidThreadCurrency { get; private set; }

        private ExpensePayer() { }

        private ExpensePayer(Guid expenseId, Guid threadMemberId, decimal amountPaidOriginalCurrency, decimal fxRateOriginalToThread)
        {
            ExpenseId = expenseId;
            ThreadMemberId = threadMemberId;
            AmountPaidOriginalCurrency = amountPaidOriginalCurrency;
            AmountPaidThreadCurrency = amountPaidOriginalCurrency * fxRateOriginalToThread;
        }

        internal static DomainResult<ExpensePayer> Create(Guid expenseId, Guid threadMemberId, decimal amountPaidOriginalCurrency, decimal fxRateOriginalToThread)
        {
            if (expenseId == default)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.ExpenseIdRequired());
            
            if (threadMemberId == default)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.ThreadMemberIdRequired());
            
            if (amountPaidOriginalCurrency <= 0)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.AmountPaidMustBeGreaterThanZero());
            
            if (fxRateOriginalToThread <= 0)
                return DomainResult<ExpensePayer>.Failure(DomainErrors.ExpensePayer.InvalidFxRate());
            
            return DomainResult<ExpensePayer>.Success(
                new ExpensePayer(
                    expenseId, 
                    threadMemberId, 
                    amountPaidOriginalCurrency, 
                    fxRateOriginalToThread));
        }
    }
}
