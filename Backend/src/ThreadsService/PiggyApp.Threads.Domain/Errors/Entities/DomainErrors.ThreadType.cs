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
                    "ThreadTypeConstants.IdIsRequired",
                    "Id is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);
            }

            public static DomainError NameIsRequired()
            {
                return new DomainError(
                    "ThreadTypeConstants.NameIsRequired",
                    "Name is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);
            }

            public static DomainError CodeIsRequired()
            {
                return new DomainError(
                    "ThreadTypeConstants.CodeIsRequired",
                    "Code is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);
            }

            public static DomainError InviteCodeMaxUsesIsRequired()
            {
                return new DomainError(
                    "ThreadTypeConstants.InviteCodeMaxUsesIsRequired",
                    "InviteCodeMaxUses is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);
            }

            public static DomainError InviteCodeLifetimeMinutesIsRequired()
            {
                return new DomainError(
                    "ThreadTypeConstants.InviteCodeLifetimeMinutesIsRequired",
                    "InviteCodeLifetimeMinutes is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);
            }
        }
    }
}
