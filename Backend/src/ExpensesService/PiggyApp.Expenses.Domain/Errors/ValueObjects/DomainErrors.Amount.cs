using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Amount
        {
            public static DomainError InvalidPrecision() =>
                new("Amount.InvalidPrecision",
                    "The currency precision must be between 0 and 4.",
                    DomainErrorType.Validation);

            public static DomainError OutOfRange() =>
                new("Amount.OutOfRange",
                    "The amount must be non-negative and fit within the decimal(19,4) range.",
                    DomainErrorType.Validation);

            public static DomainError TooManyFractionalDigits(int currencyPrecision) =>
                new("Amount.TooManyFractionalDigits",
                    $"The amount can have at most {currencyPrecision} fractional digits.",
                    DomainErrorType.Validation);
        }
    }
}
