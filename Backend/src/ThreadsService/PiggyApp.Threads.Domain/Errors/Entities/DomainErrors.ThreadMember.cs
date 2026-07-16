using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ThreadMember
        {
            public static DomainError ThreadIdRequired() =>
                new DomainError(
                    "ThreadMember.ThreadIdRequired",
                    "Thread ID is required.",
                    DomainErrorType.Validation);

            public static DomainError RoleIdRequired() =>
                new DomainError(
                    "ThreadMember.RoleIdRequired",
                    "Role ID is required.",
                    DomainErrorType.Validation);

            public static DomainError ProfileIdCannotBeEmpty() =>
                new DomainError(
                    "ThreadMember.ProfileIdCannotBeEmpty",
                    "Profile ID cannot be empty.",
                    DomainErrorType.Validation);

            public static DomainError ProfileAlreadyAssigned() =>
                new DomainError(
                    "ThreadMember.ProfileAlreadyAssigned",
                    "A profile is already assigned to this thread member.",
                    DomainErrorType.Validation);

            public static DomainError DisplayNameValidationError(DomainError displayNameError) =>
                new DomainError(
                    $"ThreadMember.{displayNameError.Code}",
                    $"Thread member display name validation error: {displayNameError.Message}",
                    DomainErrorType.Validation);

            public static DomainError DeletedMemberCannotBeModified() =>
                new DomainError(
                    "ThreadMember.DeletedMemberCannotBeModified",
                    "Deleted thread member cannot be modified.");

            public static DomainError ProfileIdRequiredToLeave() =>
                new DomainError(
                    "ThreadMember.ProfileIdRequiredToLeave",
                    "Only a thread member with an assigned profile can leave the thread.",
                    DomainErrorType.Validation);

            public static DomainError AlreadyActive() =>
                new DomainError(
                    "ThreadMember.AlreadyActive",
                    "Thread member is already active.");

            public static DomainError AlreadyDeleted() =>
                new DomainError(
                    "ThreadMember.AlreadyDeleted",
                    "Thread member has already been deleted.");

            public static DomainError MemberHasNotLeft() =>
                new DomainError(
                    "ThreadMember.MemberHasNotLeft",
                    "Thread member has not left the thread.");

            public static DomainError LeftAtCannotBeBeforeJoinedAt() =>
                new DomainError(
                    "ThreadMember.LeftAtCannotBeBeforeJoinedAt",
                    "Thread member leave date cannot be earlier than join date.",
                    DomainErrorType.Validation);

            public static DomainError JoinedAtCannotBeBeforeLeftAt() =>
                new DomainError(
                    "ThreadMember.JoinedAtCannotBeBeforeLeftAt",
                    "Thread member rejoin date cannot be earlier than leave date.",
                    DomainErrorType.Validation);

            public static DomainError DeletedAtCannotBeBeforeJoinedAt() =>
                new DomainError(
                    "ThreadMember.DeletedAtCannotBeBeforeJoinedAt",
                    "Thread member deletion date cannot be earlier than join date.",
                    DomainErrorType.Validation);
        }
    }
}

