using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static class Username
        {
            public static DomainError UsernameTooShort()
            {
                return new DomainError(
                    "Username.TooShort",
                    "Username must be at least 3 characters long.",
                    DomainErrorType.Validation);
            }
            public static DomainError UsernameTooLong()
            {
                return new DomainError(
                    "Username.TooLong",
                    "Username must be at most 50 characters long.",
                    DomainErrorType.Validation);
            }
        }
    }
}