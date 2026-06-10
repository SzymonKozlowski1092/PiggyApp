using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadMemberDisplayName
        {
            public static DomainError Required()
            {
                return new DomainError(
                    "ThreadMemberDisplayName.Required",
                    "Thread member display name is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooShort()
            {
                return new DomainError(
                    "ThreadMemberDisplayName.TooShort",
                    "Thread member display name must be at least 2 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooLong()
            {
                return new DomainError(
                    "ThreadMemberDisplayName.TooLong",
                    "Thread member display name must be at most 80 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidCharacters()
            {
                return new DomainError(
                    "ThreadMemberDisplayName.InvalidCharacters",
                    "Thread member display name contains invalid characters.",
                    DomainErrorType.Validation);
            }
        }
    }
}
