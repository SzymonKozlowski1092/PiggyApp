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

            public static DomainError InvalidFxRate() =>
                new("ExpensePayer.InvalidFxRate",
                    "The FX rate must be greater than 0.");
        }
    }
}
