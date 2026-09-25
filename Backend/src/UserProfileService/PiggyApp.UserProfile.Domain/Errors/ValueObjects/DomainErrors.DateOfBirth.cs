using PiggyApp.Backend.Shared.Domain.Results.Errors;

namespace PiggyApp.UserProfile.Domain.Errors
{
    public static partial class DomainErrors
    {
        public static DomainError DateOfBirthCannotBeInTheFuture() => new DomainError(
                "DateOfBirth.CannotBeInTheFuture",
                "Date of birth cannot be in the future.",
                DomainErrorType.Validation);
    }
}
