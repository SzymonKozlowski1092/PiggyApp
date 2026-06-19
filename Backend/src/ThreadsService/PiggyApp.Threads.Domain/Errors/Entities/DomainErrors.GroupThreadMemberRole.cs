using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class GroupThreadMemberRole
        {
            public static DomainError IdIsRequired() =>
                new DomainError(
                    "GroupThreadMemberRole.IdIsRequired",
                    "Id is required for GroupThreadMemberRole.",
                    DomainErrorType.Validation);

            public static DomainError NameIsRequired() =>
                new DomainError(
                    "GroupThreadMemberRole.NameIsRequired",
                    "Name is required for GroupThreadMemberRole.",
                    DomainErrorType.Validation);

            public static DomainError CodeIsRequired() =>
                new DomainError(
                    "GroupThreadMemberRole.CodeIsRequired",
                    "Code is required for GroupThreadMemberRole.",
                    DomainErrorType.Validation);
        }
    }
}
