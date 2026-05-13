using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static class UserPreferences
        {
            public static DomainError UserIdRequired() =>
                new DomainError(
                    "UserPreferences.UserIdRequired", 
                    "User ID is required.",
                    DomainErrorType.Validation);

            public static DomainError CurrencyRequired() =>
                new DomainError(
                    "UserPreferences.CurrencyRequired",
                    "Currency ID is required and must be greater than zero.",
                    DomainErrorType.Validation);

            public static DomainError LanguageRequired() =>
                new DomainError(
                    "UserPreferences.LanguageRequired",
                    "Language ID is required and must be greater than zero.",
                    DomainErrorType.Validation);
        }
    }
}
