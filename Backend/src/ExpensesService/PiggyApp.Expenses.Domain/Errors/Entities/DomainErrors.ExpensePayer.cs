using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpensePayer
        {
            public static DomainError ExpenseIdRequired() =>
                new("ExpensePayer.ExpenseIdRequired",
                    "The ExpenseId is required.");

            public static DomainError ThreadMemberIdRequired() =>
                new("ExpensePayer.ThreadMemberIdRequired",
                    "The ThreadMemberId is required.");

            public static DomainError AmountPaidMustBeGreaterThanZero() =>
                new("ExpensePayer.AmountPaidMustBeGreaterThanZero",
                    "The AmountPaid must be greater than zero.");

            public static DomainError AmountPaidOutOfRange() =>
                new("ExpensePayer.AmountPaidOutOfRange",
                    "The original payment amount is outside the decimal(19,4) range.",
                    DomainErrorType.Validation);

            public static DomainError AmountPaidTooManyFractionalDigits(int originalCurrencyPrecision) =>
                new("ExpensePayer.AmountPaidTooManyFractionalDigits",
                    $"The original payment amount can have at most {originalCurrencyPrecision} fractional digits for the expense currency.",
                    DomainErrorType.Validation);

            public static DomainError InvalidFxRate() =>
                new("ExpensePayer.InvalidFxRate",
                    "The FX rate must be greater than 0.");

            public static DomainError InvalidThreadAmount() =>
                new("ExpensePayer.InvalidThreadAmount",
                    "The converted payment amount cannot be negative.");

            public static DomainError ThreadAmountOutOfRange() =>
                new("ExpensePayer.ThreadAmountOutOfRange",
                    "The converted payment amount is outside the decimal(19,4) range.",
                    DomainErrorType.Validation);
        }
    }
}
