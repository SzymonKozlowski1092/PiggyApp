using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class AllocationPrecision
        {
            public static DomainError InvalidOriginalCurrencyScale() =>
                new(
                    "AllocationPrecision.InvalidOriginalCurrencyScale",
                    "The original currency scale must be between 0 and 4 decimal places.",
                    DomainErrorType.Validation);

            public static DomainError InvalidThreadCurrencyScale() =>
                new(
                    "AllocationPrecision.InvalidThreadCurrencyScale",
                    "The thread currency scale must be between 0 and 4 decimal places.",
                    DomainErrorType.Validation);
        }
    }
}
