using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class GroupThreadName
        {
            public static DomainError Required()
            {
                return new DomainError(
                    "GroupThreadName.Required",
                    "Thread name is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooShort()
            {
                return new DomainError(
                    "GroupThreadName.TooShort",
                    "Thread name must be at least 2 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooLong()
            {
                return new DomainError(
                    "GroupThreadName.TooLong",
                    "Thread name must be at most 100 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidCharacters()
            {
                return new DomainError(
                    "GroupThreadName.InvalidCharacters",
                    "Thread name contains invalid characters.",
                    DomainErrorType.Validation);
            }
        }
    }
}
