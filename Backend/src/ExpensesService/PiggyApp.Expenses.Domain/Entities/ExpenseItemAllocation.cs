using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations;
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

        private static DomainResult<ExpenseItemAllocation> Create(
            Guid expenseItemId,
            CalculatedAllocation allocation)
        {
            if (expenseItemId == Guid.Empty)
                return DomainResult<ExpenseItemAllocation>.Failure(
                    DomainErrors.ExpenseItemAllocation.ExpenseItemIdRequired());

            if (allocation.ThreadMemberId == Guid.Empty)
                return DomainResult<ExpenseItemAllocation>.Failure(
                    DomainErrors.ExpenseItemAllocation.ThreadMemberIdRequired());

            var splitWeightResult = SplitWeight.Create(allocation.SplitWeight);
            if (splitWeightResult.IsFailure)
                return DomainResult<ExpenseItemAllocation>.Failure(splitWeightResult.Error!);

            if (allocation.AmountOwedOriginalCurrency <= 0m || allocation.AmountOwedThreadCurrency <= 0m)
                return DomainResult<ExpenseItemAllocation>.Failure(
                    DomainErrors.ExpenseItemAllocation.AmountsMustBePositive());

            return DomainResult<ExpenseItemAllocation>.Success(new ExpenseItemAllocation(
                expenseItemId,
                allocation.ThreadMemberId,
                splitWeightResult.Value!,
                allocation.AmountOwedOriginalCurrency,
                allocation.AmountOwedThreadCurrency));
        }

        internal static DomainResult<IReadOnlyList<ExpenseItemAllocation>> CreateAllocations(
            Guid expenseItemId,
            AllocationContext context,
            SplitDefinition split)
        {
            var validationResult = ValidateAndGetMemberIds(expenseItemId, context, split);
            if (validationResult.IsFailure)
                return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(validationResult.Error!);

            var remainingMembers = validationResult.Value!;

            var calculateResult = AllocationCalculatorDispatcher.Calculate(context, split);
            if (calculateResult.IsFailure)
                return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(calculateResult.Error!);

            var calculated = calculateResult.Value!;
            if (calculated.Count != remainingMembers.Count)
                return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(
                    DomainErrors.Allocation.InvalidCalculatedMembers());

            var allocations = new List<ExpenseItemAllocation>(calculated.Count);
            foreach (var allocation in calculated)
            {
                if (!remainingMembers.Remove(allocation.ThreadMemberId))
                    return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(
                        DomainErrors.Allocation.InvalidCalculatedMembers());

                if (decimal.Round(allocation.AmountOwedOriginalCurrency, context.Precision.OriginalCurrencyScale) != allocation.AmountOwedOriginalCurrency ||
                    decimal.Round(allocation.AmountOwedThreadCurrency, context.Precision.ThreadCurrencyScale) != allocation.AmountOwedThreadCurrency)
                {
                    return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(
                        DomainErrors.Allocation.InvalidCalculatedAmounts());
                }

                var createResult = Create(expenseItemId, allocation);
                if (createResult.IsFailure)
                    return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(createResult.Error!);

                allocations.Add(createResult.Value!);
            }

            if (allocations.Sum(x => x.AmountOwedOriginalCurrency) != context.TotalOriginalCurrency ||
                allocations.Sum(x => x.AmountOwedThreadCurrency) != context.TotalThreadCurrency)
            {
                return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Failure(
                    DomainErrors.Allocation.InvalidCalculatedAmounts());
            }

            return DomainResult<IReadOnlyList<ExpenseItemAllocation>>.Success(allocations.AsReadOnly());
        }

        private static DomainResult<HashSet<Guid>> ValidateAndGetMemberIds(
            Guid expenseItemId,
            AllocationContext context,
            SplitDefinition split)
        {
            if (expenseItemId == Guid.Empty)
                return DomainResult<HashSet<Guid>>.Failure(
                    DomainErrors.ExpenseItemAllocation.ExpenseItemIdRequired());

            if (context is null)
                return DomainResult<HashSet<Guid>>.Failure(
                    DomainErrors.Allocation.ContextRequired());

            if (split is null)
                return DomainResult<HashSet<Guid>>.Failure(
                    DomainErrors.Allocation.SplitRequired());

            var memberIds = split.GetThreadMemberIds().ToArray();
            if (memberIds.Length == 0)
                return DomainResult<HashSet<Guid>>.Failure(
                    DomainErrors.Allocation.MembersRequired());

            if (memberIds.Contains(Guid.Empty))
                return DomainResult<HashSet<Guid>>.Failure(
                    DomainErrors.ExpenseItemAllocation.ThreadMemberIdRequired());

            var uniqueMemberIds = memberIds.ToHashSet();
            if (uniqueMemberIds.Count != memberIds.Length)
                return DomainResult<HashSet<Guid>>.Failure(
                    DomainErrors.Allocation.DuplicateMembers());

            return DomainResult<HashSet<Guid>>.Success(uniqueMemberIds);
        }
    }
}
