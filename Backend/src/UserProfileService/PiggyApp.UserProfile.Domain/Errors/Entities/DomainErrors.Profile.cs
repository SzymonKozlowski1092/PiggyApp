using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static class Profile
        {
            public static DomainError UserIdRequired()
            {
                return new DomainError(
                    "Profile.UserIdRequired",
                    "User ID is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError UsernameRequired()
            {
                return new DomainError(
                    "Profile.UsernameRequired",
                    "Username is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError UsernameValidationError(DomainError usernameError)
            {
                return new DomainError(
                    $"Profile.{usernameError.Code}",
                    $"Profile username validation error: {usernameError.Message}",
                    DomainErrorType.Validation);
            }

            public static DomainError AvatarUrlValidationError(DomainError avatarUrlError)
            {
                return new DomainError(
                    $"Profile.{avatarUrlError.Code}",
                    $"Profile avatar URL validation error: {avatarUrlError.Message}",
                    DomainErrorType.Validation);
            }
        }
    }
}
