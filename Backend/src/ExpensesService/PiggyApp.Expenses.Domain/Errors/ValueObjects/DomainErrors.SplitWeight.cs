using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class SplitWeight
        {
            public static DomainError Invalid() =>
                new(
                    "SplitWeight.Invalid",
                    "Split weight must be greater than 0.",
                    DomainErrorType.Validation);
        }
    }
}
