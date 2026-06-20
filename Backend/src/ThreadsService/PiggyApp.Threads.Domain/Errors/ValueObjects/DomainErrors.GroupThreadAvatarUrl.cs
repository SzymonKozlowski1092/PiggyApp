using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class GroupThreadAvatarUrl
        {
            public static DomainError Required() =>
                new(
                    "AvatarUrl.Required",
                    "Thread avatar URL is required.",
                    DomainErrorType.Validation);

            public static DomainError TooLong() =>
                new(
                    "AvatarUrl.TooLong",
                    "Thread avatar URL is too long.",
                    DomainErrorType.Validation);

            public static DomainError InvalidFormat() =>
                new(
                    "AvatarUrl.InvalidFormat",
                    "Thread avatar URL must be an absolute HTTP or HTTPS URL.",
                    DomainErrorType.Validation);
        }
    }
}
