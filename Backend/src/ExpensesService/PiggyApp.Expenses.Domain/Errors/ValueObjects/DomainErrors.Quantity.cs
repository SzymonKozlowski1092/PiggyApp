using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Quantity
        {
            public static DomainError MustBePositive() =>
                new(
                    "Quantity.MustBePositive",
                    "The quantity must be greater than zero.",
                    DomainErrorType.Validation);

            public static DomainError OutOfRange() =>
                new(
                    "Quantity.OutOfRange",
                    "The quantity is outside the decimal(14,4) range.",
                    DomainErrorType.Validation);

            public static DomainError TooManyFractionalDigits() =>
                new(
                    "Quantity.TooManyFractionalDigits",
                    "The quantity can have at most 4 fractional digits.",
                    DomainErrorType.Validation);
        }
    }
}
