using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class GroupThreadMemberDisplayName
        {
            public static DomainError Required()
            {
                return new DomainError(
                    "GroupThreadMemberDisplayName.Required",
                    "Thread member display name is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooShort()
            {
                return new DomainError(
                    "GroupThreadMemberDisplayName.TooShort",
                    "Thread member display name must be at least 2 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError TooLong()
            {
                return new DomainError(
                    "GroupThreadMemberDisplayName.TooLong",
                    "Thread member display name must be at most 80 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidCharacters()
            {
                return new DomainError(
                    "GroupThreadMemberDisplayName.InvalidCharacters",
                    "Thread member display name contains invalid characters.",
                    DomainErrorType.Validation);
            }
        }
    }
}
