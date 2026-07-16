using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadMemberDisplayName
        {
            public static DomainError Required() =>
                new(
                    "ThreadMemberDisplayName.Required",
                    "Thread member display name is required.",
                    DomainErrorType.Validation);

            public static DomainError TooShort() =>
                new(
                    "ThreadMemberDisplayName.TooShort",
                    "Thread member display name must be at least 2 characters long.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "ThreadMemberDisplayName.TooLong",
                    "Thread member display name must be at most 80 characters long.",
                    DomainErrorType.Validation);

            public static DomainError InvalidCharacters() =>
                new(
                    "ThreadMemberDisplayName.InvalidCharacters",
                    "Thread member display name contains invalid characters.",
                    DomainErrorType.Validation);
        }
    }
}
