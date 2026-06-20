using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class InviteCode
        {
            public static DomainError CodeRequired() => 
                new DomainError(
                    "InviteCode.CodeRequired",
                    "Invite code is required.",
                    DomainErrorType.Validation);

            public static DomainError GroupThreadIdRequired() =>
                new DomainError(
                    "InviteCode.GroupThreadIdRequired",
                    "Group thread ID is required.",
                    DomainErrorType.Validation);

            public static DomainError CreatedByProfileIdRequired() => 
                new DomainError(
                    "InviteCode.CreatedByProfileIdRequired",
                    "Creator profile ID is required.",
                    DomainErrorType.Validation);

            public static DomainError CurrencyCodeValidationError(DomainError currencyCodeError) =>
                new(
                    $"InviteCode.{currencyCodeError.Code}",
                    $"Contact invite currency code validation error: {currencyCodeError.Message}",
                    DomainErrorType.Validation);

            public static DomainError CodeValidationError(DomainError codeError) =>
                new DomainError(
                    $"InviteCode.{codeError.Code}",
                    $"Invite code validation error: {codeError.Message}",
                    DomainErrorType.Validation);

            public static DomainError ExpirationDateMustBeInFuture() =>
                new DomainError(
                    "InviteCode.ExpirationDateMustBeInFuture",
                    "Invite code expiration date must be in the future.",
                    DomainErrorType.Validation);

            public static DomainError CreatedAtRequired() =>
                new DomainError(
                    "InviteCode.CreatedAtRequired",
                    "Invite code creation date is required.",
                    DomainErrorType.Validation);

            public static DomainError MaxUsesRequired() =>
                new DomainError(
                    "InviteCode.MaxUsesRequired",
                    "Invite code max uses must be greater than zero.",
                    DomainErrorType.Validation);

            public static DomainError Revoked() =>
                new DomainError(
                    "InviteCode.Revoked",
                    "Invite code has been revoked.");

            public static DomainError Expired() =>
                new DomainError(
                    "InviteCode.Expired",
                    "Invite code has expired.");

            public static DomainError MaxUsesReached() =>
                new DomainError(
                    "InviteCode.MaxUsesReached",
                    "Invite code has reached its usage limit.");

            public static DomainError AlreadyRevoked() =>
                new DomainError(
                    "InviteCode.AlreadyRevoked",
                    "Invite code has already been revoked.");

            public static DomainError RevokedAtCannotBeBeforeCreatedAt() =>
                new DomainError(
                    "InviteCode.RevokedAtCannotBeBeforeCreatedAt",
                    "Invite code revocation date cannot be earlier than creation date.",
                    DomainErrorType.Validation);

            public static DomainError UsageAttemptCannotBeBeforeCreatedAt() =>
                new DomainError(
                    "InviteCode.UsageAttemptCannotBeBeforeCreatedAt",
                    "Invite code usage attempt date cannot be earlier than creation date.",
                    DomainErrorType.Validation);
        }
    }
}
