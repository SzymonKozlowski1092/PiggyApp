using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;
using System.Xml.Linq;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadType
        {
            public static DomainError IdIsRequired()
            {
                return new DomainError(
                    "ThreadType.IdIsRequired",
                    "Id is required for ThreadType.",
                    DomainErrorType.Validation);
            }

            public static DomainError NameIsRequired()
            {
                return new DomainError(
                    "ThreadType.NameIsRequired",
                    "Name is required for ThreadType.",
                    DomainErrorType.Validation);
            }

            public static DomainError InviteCodeMaxUsesIsRequired()
            {
                return new DomainError(
                    "ThreadType.InviteCodeMaxUsesIsRequired",
                    "InviteCodeMaxUses is required for ThreadType.",
                    DomainErrorType.Validation);
            }

            public static DomainError InviteCodeLifetimeMinutesIsRequired()
            {
                return new DomainError(
                    "ThreadType.InviteCodeLifetimeMinutesIsRequired",
                    "InviteCodeLifetimeMinutes is required for ThreadType.",
                    DomainErrorType.Validation);
            }
        }
    }
}
