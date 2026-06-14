using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadMemberRole
        {
            public static DomainError IdIsRequired()
            {
                return new DomainError(
                    "ThreadMemberRoleConstants.IdIsRequired",
                    "Id is required for ThreadMemberRoleConstants.",
                    DomainErrorType.Validation);
            }
            public static DomainError NameIsRequired()
            {
                return new DomainError(
                    "ThreadMemberRoleConstants.NameIsRequired",
                    "Name is required for ThreadMemberRoleConstants.",
                    DomainErrorType.Validation);
            }

            public static DomainError CodeIsRequired()
            {
                return new DomainError(
                    "ThreadMemberRoleConstants.CodeIsRequired",
                    "Code is required for ThreadMemberRoleConstants.",
                    DomainErrorType.Validation);
            }
        }
    }
}
