using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class Thread
        {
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
                new(
                    "Thread.CannotAddMember",
                    $"Cannot add member to the thread. Reason: {memberError.Message}");

            public static DomainError MemberNotFound(Guid memberId) =>
                new(
                    "Thread.MemberNotFound",
                    $"Thread member with ID {memberId} was not found.");

            public static DomainError CannotDeleteMember(DomainError memberError) =>
                new(
                    "Thread.CannotDeleteMember",
                    $"Cannot remove member from the thread. Reason: {memberError.Message}");

            public static DomainError CannotAssignProfile(DomainError memberError) =>
                new(
                    "Thread.CannotAssignProfile",
                    $"Cannot assign a profile to the thread member. Reason: {memberError.Message}");

            public static DomainError IsAlreadyMember(Guid profileId, Guid groupThreadId) =>
                new(
                    "Thread.IsAlreadyMember",
                    $"User with profile ID {profileId} is already a member of thread {groupThreadId}.");
        }
    }
}
