using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem;

namespace PiggyApp.Expenses.Domain.Entities
{
    public sealed class ExpenseItemAllocation
    {
        public Guid ExpenseItemId { get; private set; }
        public Guid ThreadMemberId { get; private set; }

        public SplitWeight SplitWeight { get; private set; } = default!;

        public decimal AmountOwedOriginalCurrency { get; private set; }
        public decimal AmountOwedThreadCurrency { get; private set; }

        private ExpenseItemAllocation() { }

        private ExpenseItemAllocation(
            Guid expenseItemId,
            Guid threadMemberId,
            SplitWeight splitWeight,
            decimal amountOwedOriginalCurrency,
            decimal amountOwedThreadCurrency)
        {
            ExpenseItemId = expenseItemId;
            ThreadMemberId = threadMemberId;
            SplitWeight = splitWeight;
            AmountOwedOriginalCurrency = amountOwedOriginalCurrency;
            AmountOwedThreadCurrency = amountOwedThreadCurrency;
        }

        public static DomainResult<ExpenseItemAllocation> Create(
            Guid expenseItemId,
            Guid threadMemberId,
            decimal splitWeight,
            decimal amountOwedOriginalCurrency,
            decimal amountOwedThreadCurrency)
        {
            if (expenseItemId == default)
                return DomainResult<ExpenseItemAllocation>.Failure(
                    DomainErrors.ExpenseItemAllocation.ExpenseItemIdRequired());

            if(threadMemberId == default)
                return DomainResult<ExpenseItemAllocation>.Failure(
                    DomainErrors.ExpenseItemAllocation.ThreadMemberIdRequired());

            var createSplitWeightResult = SplitWeight.Create(splitWeight);
            if (createSplitWeightResult.IsFailure)
                return DomainResult<ExpenseItemAllocation>.Failure(createSplitWeightResult.Error!);

            return DomainResult<ExpenseItemAllocation>.Success(new ExpenseItemAllocation(
                expenseItemId,
                threadMemberId,
                createSplitWeightResult.Value!,
                amountOwedOriginalCurrency,
                amountOwedThreadCurrency));
        }
    }
}
