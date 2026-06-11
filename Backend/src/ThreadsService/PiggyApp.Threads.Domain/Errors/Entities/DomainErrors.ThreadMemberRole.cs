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
                    "ThreadMemberRole.IdIsRequired",
                    "Id is required for ThreadMemberRole.",
                    DomainErrorType.Validation);
            }
            public static DomainError NameIsRequired()
            {
                return new DomainError(
                    "ThreadMemberRole.NameIsRequired",
                    "Name is required for ThreadMemberRole.",
                    DomainErrorType.Validation);
            }
        }
    }
}
