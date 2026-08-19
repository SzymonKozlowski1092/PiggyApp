using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class SplitMethod
        {
            public static DomainError InvalidId() =>
                new DomainError("SplitMethod.InvalidId", "The split method ID must be greater than zero.");
        }
    }
}
