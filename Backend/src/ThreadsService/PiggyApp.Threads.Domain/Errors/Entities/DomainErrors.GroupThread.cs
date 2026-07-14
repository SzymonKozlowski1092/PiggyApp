using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class GroupThread
        {
            public static DomainError NameValidationError(DomainError nameError) =>
                new(
                    $"GroupThread.{nameError.Code}",
                    $"Group thread name validation error: {nameError.Message}",
                    DomainErrorType.Validation);

            public static DomainError AvatarUrlValidationError(DomainError avatarUrlError) =>
                new(
                    $"GroupThread.{avatarUrlError.Code}",
                    $"Group thread avatar URL validation error: {avatarUrlError.Message}",
                    DomainErrorType.Validation);
        }
    }
}
