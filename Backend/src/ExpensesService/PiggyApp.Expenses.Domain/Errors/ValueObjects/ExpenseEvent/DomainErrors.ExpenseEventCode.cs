using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpenseEventCode
        {
            public static DomainError Required() =>
                new(
                    "ExpenseEventCode.Required",
                    "Expense event code is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ExpenseEventCode.TooLong",
                    "Expense event code must be at most 5 characters long.",
                    DomainErrorType.Validation);
        }
    }
}
