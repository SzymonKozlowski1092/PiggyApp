using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations
{
    public sealed record AllocationPrecision
    {
        public const MidpointRounding RoundingMode = MidpointRounding.ToEven;

        public int OriginalCurrencyScale { get; }
        public int ThreadCurrencyScale { get; }

        private AllocationPrecision(
            int originalCurrencyScale,
            int threadCurrencyScale)
        {
            OriginalCurrencyScale = originalCurrencyScale;
            ThreadCurrencyScale = threadCurrencyScale;
        }

        public static DomainResult<AllocationPrecision> Create(
            int originalCurrencyScale,
            int threadCurrencyScale)
        {
            if (originalCurrencyScale is < CurrencySnapshot.MinPrecision or > CurrencySnapshot.MaxPrecision)
                return DomainResult<AllocationPrecision>.Failure(
                    DomainErrors.AllocationPrecision.InvalidOriginalCurrencyScale());

            if (threadCurrencyScale is < CurrencySnapshot.MinPrecision or > CurrencySnapshot.MaxPrecision)
                return DomainResult<AllocationPrecision>.Failure(
                    DomainErrors.AllocationPrecision.InvalidThreadCurrencyScale());

            return DomainResult<AllocationPrecision>.Success(
                new AllocationPrecision(originalCurrencyScale, threadCurrencyScale));
        }
    }
}
