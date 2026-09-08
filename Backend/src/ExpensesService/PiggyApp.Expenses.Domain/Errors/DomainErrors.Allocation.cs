using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Allocation
        {
            public static DomainError SplitRequired() =>
                new("Allocation.SplitRequired", "A split definition is required.");

            public static DomainError ContextRequired() =>
                new("Allocation.ContextRequired", "An allocation context is required.");

            public static DomainError MembersRequired() =>
                new("Allocation.MembersRequired", "At least one thread member is required.");

            public static DomainError DuplicateMembers() =>
                new("Allocation.DuplicateMembers", "Thread members must be unique within a split.");

            public static DomainError PrecisionRequired() =>
                new("Allocation.PrecisionRequired", "Allocation precision is required.", DomainErrorType.Validation);

            public static DomainError InvalidTotals() =>
                new("Allocation.InvalidTotals", "Both item totals must be positive after rounding.");

            public static DomainError EqualSplitAmountsTooSmall() =>
                new("Allocation.EqualSplitAmountsTooSmall", "An equal split requires at least one minimum currency unit per member in both currencies.");

            public static DomainError AmountsOutOfRange() =>
                new("Allocation.AmountsOutOfRange", "The item totals exceed the supported allocation calculation range for the selected currency scales.");

            public static DomainError UnsupportedSplit() =>
                new("Allocation.UnsupportedSplit", "The split definition is not supported.");

            public static DomainError CalculatorNotImplemented(int splitMethodId) =>
                new("Allocation.CalculatorNotImplemented", $"The calculator for split method {splitMethodId} has not been implemented yet.");

            public static DomainError InvalidCalculatedMembers() =>
                new("Allocation.InvalidCalculatedMembers", "The result must contain exactly one allocation for each requested member.");

            public static DomainError InvalidCalculatedAmounts() =>
                new("Allocation.InvalidCalculatedAmounts", "Allocation amounts must respect currency precision and sum to the item totals in both currencies.");
        }
    }
}
