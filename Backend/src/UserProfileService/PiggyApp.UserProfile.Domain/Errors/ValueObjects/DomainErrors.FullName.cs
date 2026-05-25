using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static class FullName
        {
            public static DomainError FirstNameEmpty() => new DomainError(
                "FullName.FirstNameEmpty", 
                "First name cannot be empty.",
                DomainErrorType.Validation);

            public static DomainError LastNameEmpty() => new DomainError(
                    "FullName.LastNameEmpty",
                    "Last name cannot be empty.",
                    DomainErrorType.Validation);

            public static DomainError FirstNameTooLong() => new DomainError(
                    "FullName.FirstNameTooLong",
                    "First name cannot exceed 100 characters.",
                    DomainErrorType.Validation);

            public static DomainError LastNameTooLong() => new DomainError(
                    "FullName.LastNameTooLong",
                    "Last name cannot exceed 100 characters.",
                    DomainErrorType.Validation);

            public static DomainError FirstNameInvalidCharacters() => new DomainError(
                    "FullName.FirstNameInvalidCharacters",
                    "First name can only contain letters.",
                    DomainErrorType.Validation);

            public static DomainError LastNameInvalidCharacters() => new DomainError(
                    "FullName.LastNameInvalidCharacters",
                    "Last name can only contain letters.",
                    DomainErrorType.Validation);
        }
    }
}
