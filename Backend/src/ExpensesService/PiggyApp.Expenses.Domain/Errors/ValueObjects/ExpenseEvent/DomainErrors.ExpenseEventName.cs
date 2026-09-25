using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpenseEventName
        {
            public static DomainError Required() =>
                new(
                    "ExpenseEventName.Required",
                    "Expense event name is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ExpenseEventName.TooLong",
                    "Expense event name must be at most 25 characters long.",
                    DomainErrorType.Validation);
        }
    }
}
