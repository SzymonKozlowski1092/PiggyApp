using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static class AvatarUrl
        {
            public static DomainError AvatarUrlInvalid()
            {
                return new DomainError(
                    "AvatarUrl.InvalidUrl",
                    "Avatar URL must be a valid HTTP or HTTPS URL.",
                    DomainErrorType.Validation);
            }

            public static DomainError AvatarUrlTooLong()
            {
                return new DomainError(
                    "AvatarUrl.TooLong",
                    "Avatar URL must be at most 3000 characters long.",
                    DomainErrorType.Validation);
            }
        }
    }
}
