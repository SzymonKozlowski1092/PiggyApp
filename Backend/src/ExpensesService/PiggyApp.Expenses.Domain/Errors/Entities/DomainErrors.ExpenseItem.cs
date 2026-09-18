using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ExpenseItem
        {
            public static DomainError ExpenseIdRequired() =>
                new("ExpenseItem.ExpenseIdRequired",
                    "The ExpenseId is required.");

            public static DomainError InvalidPosition() =>
                new("ExpenseItem.InvalidPosition",
                    "The position must be greater than or equal to 0.");

            public static DomainError InvalidUnitCostOriginalCurrency() =>
                new("ExpenseItem.InvalidUnitCostOriginalCurrency",
                    "The unit cost in original currency must be positive, within the supported monetary range, and respect the currency precision.");

            public static DomainError InvalidQuantity() =>
                new("ExpenseItem.InvalidQuantity",
                    "The quantity must be greater than 0.");

            public static DomainError InvalidFxRateOriginalToThread() =>
                new("ExpenseItem.InvalidFxRateOriginalToThread",
                    "The FX rate from original to thread currency must be greater than 0.");

            public static DomainError InvalidSplitMethodId() =>
                new("ExpenseItem.InvalidSplitMethodId",
                    "The split method ID must be greater than 0.");
        }
    }
}
