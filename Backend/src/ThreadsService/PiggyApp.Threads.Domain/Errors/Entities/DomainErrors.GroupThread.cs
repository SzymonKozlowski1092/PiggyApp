using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class GroupThread
        {
            public static DomainError NameValidationError(DomainError nameError) =>
                new(
                    $"GroupThread.{nameError.Code}",
                    $"Group thread name validation error: {nameError.Message}",
                    DomainErrorType.Validation);

            public static DomainError AvatarUrlValidationError(DomainError avatarUrlError) =>
                new(
                    $"GroupThread.{avatarUrlError.Code}",
                    $"Group thread avatar URL validation error: {avatarUrlError.Message}",
                    DomainErrorType.Validation);

            public static DomainError CannotAddMember(DomainError memberError) =>
                new(
                    "GroupThread.CannotAddMember",
                    $"Cannot add member to the group thread. Reason: {memberError.Message}");

            public static DomainError MemberNotFound(Guid memberId) =>
                new(
                    "GroupThread.MemberNotFound",
                    $"Group thread member with ID {memberId} was not found.");

            public static DomainError CannotDeleteMember(DomainError memberError) =>
                new(
                    "GroupThread.CannotDeleteMember",
                    $"Cannot remove member from the group thread. Reason: {memberError.Message}");

            public static DomainError IsAlreadyMember(Guid profileId, Guid groupThreadId) =>
                new(
                    "GroupThread.IsAlreadyMember",
                    $"User with profile ID {profileId} is already a member of group thread {groupThreadId}.");
        }
    }
}
