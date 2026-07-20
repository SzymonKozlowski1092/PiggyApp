using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Money
        {
            public static DomainError CurrencyRequired() =>
                new(
                    "Money.CurrencyRequired",
                    "Currency is required for a monetary amount.",
                    DomainErrorType.Validation);

            public static DomainError TooManyFractionalDigits() =>
                new(
                    "Money.TooManyFractionalDigits",
                    "A monetary amount can have at most 4 fractional digits.",
                    DomainErrorType.Validation);

            public static DomainError AmountOutOfRange() =>
                new(
                    "Money.AmountOutOfRange",
                    "The monetary amount is outside the decimal(19,4) range.",
                    DomainErrorType.Validation);

            public static DomainError OperandRequired() =>
                new(
                    "Money.OperandRequired",
                    "The monetary operand is required.",
                    DomainErrorType.Validation);

            public static DomainError CurrencyMismatch(
                string expectedCurrency,
                string actualCurrency) =>
                new(
                    "Money.CurrencyMismatch",
                    $"Cannot perform an operation on {expectedCurrency} and {actualCurrency}.",
                    DomainErrorType.BusinessRule);
        }
    }
}