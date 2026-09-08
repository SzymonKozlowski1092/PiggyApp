using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseItemAllocations
{
    public sealed record AllocationPrecision
    {
        public const int MaxCurrencyScale = 4;

        public int OriginalCurrencyScale { get; }
        public int ThreadCurrencyScale { get; }
        public MidpointRounding RoundingMode { get; }

        private AllocationPrecision(
            int originalCurrencyScale,
            int threadCurrencyScale,
            MidpointRounding roundingMode)
        {
            OriginalCurrencyScale = originalCurrencyScale;
            ThreadCurrencyScale = threadCurrencyScale;
            RoundingMode = roundingMode;
        }

        public static DomainResult<AllocationPrecision> Create(
            int originalCurrencyScale,
            int threadCurrencyScale,
            MidpointRounding roundingMode)
        {
            if (originalCurrencyScale is < 0 or > MaxCurrencyScale)
                return DomainResult<AllocationPrecision>.Failure(
                    DomainErrors.AllocationPrecision.InvalidOriginalCurrencyScale());

            if (threadCurrencyScale is < 0 or > MaxCurrencyScale)
                return DomainResult<AllocationPrecision>.Failure(
                    DomainErrors.AllocationPrecision.InvalidThreadCurrencyScale());

            if (!Enum.IsDefined(roundingMode))
                return DomainResult<AllocationPrecision>.Failure(
                    DomainErrors.AllocationPrecision.InvalidRoundingMode());

            return DomainResult<AllocationPrecision>.Success(
                new AllocationPrecision(originalCurrencyScale, threadCurrencyScale, roundingMode));
        }
    }
}
