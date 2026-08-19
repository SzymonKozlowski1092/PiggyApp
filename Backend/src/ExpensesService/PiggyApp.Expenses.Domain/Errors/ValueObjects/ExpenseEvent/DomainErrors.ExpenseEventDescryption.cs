using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpenseEventDescryption
        {
            public static DomainError Required() =>
                new(
                    "ExpenseEventDescryption.Required",
                    "Expense event description is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ExpenseEventDescryption.TooLong",
                    "Expense event description must be at most 200 characters long.",
                    DomainErrorType.Validation);
        }
    }
}
