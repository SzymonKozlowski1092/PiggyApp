using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        public static class InviteCodeValue
        {
            public static DomainError Required()
            {
                return new DomainError(
                    "InviteCodeValue.Required",
                    "Invite code is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidLength()
            {
                return new DomainError(
                    "InviteCodeValue.InvalidLength",
                    "Invite code must be exactly 8 characters long.",
                    DomainErrorType.Validation);
            }

            public static DomainError InvalidCharacters()
            {
                return new DomainError(
                    "InviteCodeValue.InvalidCharacters",
                    "Invite code contains invalid characters.",
                    DomainErrorType.Validation);
            }
        }
    }
}
