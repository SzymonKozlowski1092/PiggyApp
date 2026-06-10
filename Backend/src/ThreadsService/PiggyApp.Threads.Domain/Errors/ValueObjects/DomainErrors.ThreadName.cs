using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadName
        {
            public static DomainError Required()
            {
                return new DomainError(
                    "ThreadName.Required",
                    "Thread name is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooShort()
            {
                return new DomainError(
                    "ThreadName.TooShort",
                    "Thread name must be at least 2 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooLong()
            {
                return new DomainError(
                    "ThreadName.TooLong",
                    "Thread name must be at most 100 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidCharacters()
            {
                return new DomainError(
                    "ThreadName.InvalidCharacters",
                    "Thread name contains invalid characters.",
                    DomainErrorType.Validation);
            }
        }
    }
}
