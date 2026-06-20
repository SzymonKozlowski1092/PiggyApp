using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class GroupThreadMember
        {
            public static DomainError GroupThreadIdRequired() =>
                new DomainError(
                    "GroupThreadMember.GroupThreadIdRequired",
                    "Group thread ID is required.",
                    DomainErrorType.Validation);

            public static DomainError RoleIdRequired() =>
                new DomainError(
                    "GroupThreadMember.RoleIdRequired",
                    "Role ID is required.",
                    DomainErrorType.Validation);

            public static DomainError ProfileIdCannotBeEmpty() =>
                new DomainError(
                    "GroupThreadMember.ProfileIdCannotBeEmpty",
                    "Profile ID cannot be empty.",
                    DomainErrorType.Validation);

            public static DomainError DisplayNameValidationError(DomainError displayNameError) =>
                new DomainError(
                    $"GroupThreadMember.{displayNameError.Code}",
                    $"Thread member display name validation error: {displayNameError.Message}",
                    DomainErrorType.Validation);

            public static DomainError DeletedMemberCannotBeModified() =>
                new DomainError(
                    "GroupThreadMember.DeletedMemberCannotBeModified",
                    "Deleted thread member cannot be modified.");

            public static DomainError ProfileIdRequiredToLeave() =>
                new DomainError(
                    "GroupThreadMember.ProfileIdRequiredToLeave",
                    "Only a thread member with an assigned profile can leave the thread.",
                    DomainErrorType.Validation);

            public static DomainError AlreadyActive() =>
                new DomainError(
                    "GroupThreadMember.AlreadyActive",
                    "Thread member is already active.");

            public static DomainError AlreadyDeleted() =>
                new DomainError(
                    "GroupThreadMember.AlreadyDeleted",
                    "Thread member has already been deleted.");

            public static DomainError MemberHasNotLeft() =>
                new DomainError(
                    "GroupThreadMember.MemberHasNotLeft",
                    "Thread member has not left the thread.");

            public static DomainError LeftAtCannotBeBeforeJoinedAt() =>
                new DomainError(
                    "GroupThreadMember.LeftAtCannotBeBeforeJoinedAt",
                    "Thread member leave date cannot be earlier than join date.",
                    DomainErrorType.Validation);

            public static DomainError JoinedAtCannotBeBeforeLeftAt() =>
                new DomainError(
                    "GroupThreadMember.JoinedAtCannotBeBeforeLeftAt",
                    "Thread member rejoin date cannot be earlier than leave date.",
                    DomainErrorType.Validation);

            public static DomainError DeletedAtCannotBeBeforeJoinedAt() =>
                new DomainError(
                    "GroupThreadMember.DeletedAtCannotBeBeforeJoinedAt",
                    "Thread member deletion date cannot be earlier than join date.",
                    DomainErrorType.Validation);
        }
    }
}
