using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class CurrencySnapshot
        {
            public static DomainError InvalidPrecision() =>
                new(
                    "CurrencySnapshot.InvalidPrecision",
                    "Currency precision must be between 0 and 4 decimal places.",
                    DomainErrorType.Validation);
        }
    }
}
