using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ExpenseItemAllocation
        {
            public static DomainError ExpenseItemIdRequired() =>
                new DomainError("ExpenseItemAllocation.ExpenseItemIdRequired", "Expense item id is required.");
            public static DomainError ThreadMemberIdRequired() =>
                new DomainError("ExpenseItemAllocation.ThreadMemberIdRequired", "Thread member id is required.");
            public static DomainError AmountsMustBePositive() =>
                new DomainError("ExpenseItemAllocation.AmountsMustBePositive", "Allocation amounts in both currencies must be greater than zero.");
        }
    }
}
