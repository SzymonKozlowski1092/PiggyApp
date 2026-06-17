using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Thread
        {
            public static DomainError ThreadTypeIdRequired() =>
                new DomainError(
                    "Thread.ThreadTypeIdRequired",
                    "Thread type ID is required.",
                    DomainErrorType.Validation);

            public static DomainError NameValidationError(DomainError nameError) =>
                new DomainError(
                    $"Thread.{nameError.Code}",
                    $"Thread name validation error: {nameError.Message}",
                    DomainErrorType.Validation);

            public static DomainError CurrencyCodeValidationError(DomainError currencyCodeError) =>
                new DomainError(
                    $"Thread.{currencyCodeError.Code}",
                    $"Thread currency code validation error: {currencyCodeError.Message}",
                    DomainErrorType.Validation);

            public static DomainError DeletedThreadCannotBeModified() => 
                new DomainError(
                    "Thread.DeletedThreadCannotBeModified",
                    "Deleted thread cannot be modified.");

            public static DomainError AlreadyDeleted() =>
                new DomainError(
                    "Thread.AlreadyDeleted",
                    "Thread has already been deleted.");

            public static DomainError NotDeleted() => 
                new DomainError(
                    "Thread.NotDeleted",
                    "Thread is not deleted.");

            public static DomainError CannotAddMember(DomainError memberError) => 
                new DomainError(
                    "Thread.CannotAddMember",
                    $"Cannot add member to the thread. Reason: {memberError.Message}");

            public static DomainError MemberNotFound(Guid memberId) =>
                new DomainError(
                    "Thread.MemberNotFound",
                    $"Thread member with ID {memberId} was not found.");

            public static DomainError CannotDeleteMember(DomainError memberError) =>
                new DomainError(
                    "Thread.CannotDeleteMember",
                    $"Cannot remove member from the thread. Reason: {memberError.Message}");

            public static DomainError IsAlreadyMember(Guid profileId, Guid threadId) =>
                new DomainError(
                    "Thread.IsAlreadyMember",
                    $"User with profile id: {profileId} is already member of thread {threadId}");
        }
    }
}
