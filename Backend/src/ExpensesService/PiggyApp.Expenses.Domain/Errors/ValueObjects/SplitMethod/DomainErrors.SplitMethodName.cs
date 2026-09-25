using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.Expenses.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class SplitMethodName
        {
            public static DomainError Required() =>
                new(
                    "SplitMethodName.Required",
                    "Split method name is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "SplitMethodName.TooLong",
                    "Split method name must be at most 25 characters long.",
                    DomainErrorType.Validation);
        }
    }
}
