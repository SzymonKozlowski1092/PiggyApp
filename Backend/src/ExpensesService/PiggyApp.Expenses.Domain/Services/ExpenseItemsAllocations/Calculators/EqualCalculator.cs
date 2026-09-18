using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations;
using PiggyApp.Expenses.Domain.Models.ExpenseItemAllocations.Splits;
using PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations.Abstractions;

namespace PiggyApp.Expenses.Domain.Services.ExpenseItemsAllocations.Calculators
{
    internal sealed class EqualCalculator : IAllocationCalculator<EqualSplit>
    {
        public DomainResult<IReadOnlyList<CalculatedAllocation>> Calculate(
            AllocationContext context,
            EqualSplit split)
        {
            if (context is null)
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.ContextRequired());

            if (split is null)
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.SplitRequired());

            var memberIds = split.GetThreadMemberIds().ToArray();
            if (memberIds.Length == 0)
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.MembersRequired());

            if (memberIds.Contains(Guid.Empty))
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.ExpenseItemAllocation.ThreadMemberIdRequired());

            if (memberIds.ToHashSet().Count != memberIds.Length)
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.DuplicateMembers());

            Array.Sort(memberIds);

            var originalFactor = GetUnitFactor(context.Precision.OriginalCurrencyScale);
            var threadFactor = GetUnitFactor(context.Precision.ThreadCurrencyScale);
            if (context.TotalOriginalCurrency.Value > decimal.MaxValue / originalFactor ||
                context.TotalThreadCurrency.Value > decimal.MaxValue / threadFactor)
            {
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.AmountsOutOfRange());
            }

            var originalUnits = context.TotalOriginalCurrency.Value * originalFactor;
            var threadUnits = context.TotalThreadCurrency.Value * threadFactor;
            if (originalUnits < memberIds.Length || threadUnits < memberIds.Length)
                return DomainResult<IReadOnlyList<CalculatedAllocation>>.Failure(
                    DomainErrors.Allocation.EqualSplitAmountsTooSmall());

            var originalRemainder = (int)(originalUnits % memberIds.Length);
            var threadRemainder = (int)(threadUnits % memberIds.Length);

            var originalBaseAmount = ((originalUnits - originalRemainder) / memberIds.Length) / originalFactor;
            var threadBaseAmount = ((threadUnits - threadRemainder) / memberIds.Length) / threadFactor;
            var originalUnit = 1m / originalFactor;
            var threadUnit = 1m / threadFactor;

            var calculatedAllocations = new List<CalculatedAllocation>(memberIds.Length);
            for (var index = 0; index < memberIds.Length; index++)
            {
                calculatedAllocations.Add(new CalculatedAllocation(
                    memberIds[index],
                    1m,
                    originalBaseAmount + (index < originalRemainder ? originalUnit : 0m),
                    threadBaseAmount + (index < threadRemainder ? threadUnit : 0m)));
            }

            return DomainResult<IReadOnlyList<CalculatedAllocation>>.Success(calculatedAllocations.AsReadOnly());
        }

        private static decimal GetUnitFactor(int scale)
        {
            var factor = 1m;
            for (var index = 0; index < scale; index++)
                factor *= 10m;

            return factor;
        }
    }
}
