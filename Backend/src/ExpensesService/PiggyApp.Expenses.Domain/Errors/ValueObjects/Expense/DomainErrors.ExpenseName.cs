using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpenseName
        {
            public static DomainError Required() =>
                new(
                    "ExpenseName.Required",
                    "Expense name is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ExpenseName.TooLong",
                    "Expense name must be at most 100 characters long.",
                    DomainErrorType.Validation);
        }
    }
}
