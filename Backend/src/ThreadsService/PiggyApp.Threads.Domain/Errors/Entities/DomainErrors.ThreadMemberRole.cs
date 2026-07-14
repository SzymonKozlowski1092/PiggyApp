using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadMemberRole
        {
            public static DomainError IdIsRequired() =>
                new DomainError(
                    "ThreadMemberRole.IdIsRequired",
                    "Id is required for ThreadMemberRole.",
                    DomainErrorType.Validation);

            public static DomainError NameIsRequired() =>
                new DomainError(
                    "ThreadMemberRole.NameIsRequired",
                    "Name is required for ThreadMemberRole.",
                    DomainErrorType.Validation);

            public static DomainError CodeIsRequired() =>
                new DomainError(
                    "ThreadMemberRole.CodeIsRequired",
                    "Code is required for ThreadMemberRole.",
                    DomainErrorType.Validation);
        }
    }
}

