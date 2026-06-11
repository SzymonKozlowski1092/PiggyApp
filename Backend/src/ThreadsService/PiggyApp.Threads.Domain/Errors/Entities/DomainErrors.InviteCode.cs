using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class InviteCode
        {
            public static DomainError CodeRequired()
            {
                return new DomainError(
                    "InviteCode.CodeRequired",
                    "Invite code is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError ThreadIdRequired()
            {
                return new DomainError(
                    "InviteCode.ThreadIdRequired",
                    "Thread ID is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError ThreadTypeIdRequired()
            {
                return new DomainError(
                    "InviteCode.ThreadTypeIdRequired",
                    "Thread type ID is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError CreatedByProfileIdRequired()
            {
                return new DomainError(
                    "InviteCode.CreatedByProfileIdRequired",
                    "Creator profile ID is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError CodeValidationError(DomainError codeError)
            {
                return new DomainError(
                    $"InviteCode.{codeError.Code}",
                    $"Invite code validation error: {codeError.Message}",
                    DomainErrorType.Validation);
            }

            public static DomainError ExpirationDateMustBeInFuture()
            {
                return new DomainError(
                    "InviteCode.ExpirationDateMustBeInFuture",
                    "Invite code expiration date must be in the future.",
                    DomainErrorType.Validation);
            }

            public static DomainError CreatedAtRequired()
            {
                return new DomainError(
                    "InviteCode.CreatedAtRequired",
                    "Invite code creation date is required.",
                    DomainErrorType.Validation);
            }

            public static DomainError MaxUsesRequired()
            {
                return new DomainError(
                    "InviteCode.MaxUsesRequired",
                    "Invite code max uses must be greater than zero.",
                    DomainErrorType.Validation);
            }

            public static DomainError Revoked()
            {
                return new DomainError(
                    "InviteCode.Revoked",
                    "Invite code has been revoked.");
            }

            public static DomainError Expired()
            {
                return new DomainError(
                    "InviteCode.Expired",
                    "Invite code has expired.");
            }

            public static DomainError MaxUsesReached()
            {
                return new DomainError(
                    "InviteCode.MaxUsesReached",
                    "Invite code has reached its usage limit.");
            }

            public static DomainError AlreadyRevoked()
            {
                return new DomainError(
                    "InviteCode.AlreadyRevoked",
                    "Invite code has already been revoked.");
            }

            public static DomainError RevokedAtCannotBeBeforeCreatedAt()
            {
                return new DomainError(
                    "InviteCode.RevokedAtCannotBeBeforeCreatedAt",
                    "Invite code revocation date cannot be earlier than creation date.",
                    DomainErrorType.Validation);
            }

            public static DomainError UsageAttemptCannotBeBeforeCreatedAt()
            {
                return new DomainError(
                    "InviteCode.UsageAttemptCannotBeBeforeCreatedAt",
                    "Invite code usage attempt date cannot be earlier than creation date.",
                    DomainErrorType.Validation);
            }
        }
    }
}
