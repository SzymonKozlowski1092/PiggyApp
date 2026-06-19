using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ContactThread
        {
            public static DomainError UserIdRequired() =>
                new(
                    "ContactThread.UserIdRequired",
                    "Both contact thread user IDs are required.",
                    DomainErrorType.Validation);

            public static DomainError UsersMustBeDifferent() =>
                new(
                    "ContactThread.UsersMustBeDifferent",
                    "A contact thread must contain two different users.",
                    DomainErrorType.Validation);

            public static DomainError UserIsNotParticipant(Guid userId) =>
                new(
                    "ContactThread.UserIsNotParticipant",
                    $"User with ID {userId} is not a participant of this contact thread.",
                    DomainErrorType.Forbidden);

            public static DomainError NameValidationError(DomainError nameError) =>
                new(
                    $"ContactThread.{nameError.Code}",
                    $"Contact name validation error: {nameError.Message}",
                    DomainErrorType.Validation);
        }
    }
}
