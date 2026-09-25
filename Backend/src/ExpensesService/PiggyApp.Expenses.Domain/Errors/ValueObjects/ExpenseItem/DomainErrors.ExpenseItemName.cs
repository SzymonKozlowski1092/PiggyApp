using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpenseItemName
        {
            public static DomainError Required() =>
                new(
                    "ExpenseItemName.Required",
                    "Expense item name is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ExpenseItemName.TooLong",
                    "Expense item name must be at most 100 characters long.",
                    DomainErrorType.Validation);
        }
    }
}
