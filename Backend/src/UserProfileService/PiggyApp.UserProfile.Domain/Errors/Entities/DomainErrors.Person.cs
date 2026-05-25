using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static class Person
        {
            public static DomainError UserIdRequired() => new DomainError(
                "Person.UserIdRequired",
                "User ID is required.",
                DomainErrorType.Validation);

            public static DomainError FullNameValidationError(DomainError fullNameError) => new DomainError(
                $"Person.{fullNameError.Code}",
                $"Validation error in Person: {fullNameError.Message}",
                DomainErrorType.Validation);

            public static DomainError DateOfBirthValidationError(DomainError dateOfBirthError) => new DomainError(
                $"Person.{dateOfBirthError.Code}",
                $"Validation error in Person: {dateOfBirthError.Message}",
                DomainErrorType.Validation);
        }
    }
}
