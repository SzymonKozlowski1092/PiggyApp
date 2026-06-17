using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;
using System.Xml.Linq;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class ThreadType
        {
            public static DomainError IdIsRequired() =>
                new DomainError(
                    "ThreadTypeConstants.IdIsRequired",
                    "Id is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);

            public static DomainError NameIsRequired() =>
                new DomainError(
                    "ThreadTypeConstants.NameIsRequired",
                    "Name is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);

            public static DomainError CodeIsRequired() =>
                new DomainError(
                    "ThreadTypeConstants.CodeIsRequired",
                    "Code is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);

            public static DomainError InviteCodeMaxUsesIsRequired() =>
                new DomainError(
                    "ThreadTypeConstants.InviteCodeMaxUsesIsRequired",
                    "InviteCodeMaxUses is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);

            public static DomainError InviteCodeLifetimeMinutesIsRequired() =>
                new DomainError(
                    "ThreadTypeConstants.InviteCodeLifetimeMinutesIsRequired",
                    "InviteCodeLifetimeMinutes is required for ThreadTypeConstants.",
                    DomainErrorType.Validation);
        }
    }
}
