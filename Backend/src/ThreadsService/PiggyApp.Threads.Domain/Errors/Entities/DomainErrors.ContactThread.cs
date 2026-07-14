using PiggyApp.Backend.Shared.Application.Domain.Results.Errors;

namespace PiggyApp.Threads.Domain.Errors
{
    internal static partial class DomainErrors
    {
        internal static class ContactThread
        {
            public static DomainError CreatorProfileIdRequired() =>
                new(
                    "ContactThread.CreatorProfileIdRequired",
                    "The contact creator profile ID is required.",
                    DomainErrorType.Validation);

            public static DomainError MemberLimitReached() =>
                new(
                    "ContactThread.MemberLimitReached",
                    "A contact thread must contain exactly two member slots.",
                    DomainErrorType.Validation);

            public static DomainError InvalidMemberRole() =>
                new(
                    "ContactThread.InvalidMemberRole",
                    "Contact thread members must use the owner role.",
                    DomainErrorType.BusinessRule);

            public static DomainError MemberCannotBeDeleted() =>
                new(
                    "ContactThread.MemberCannotBeDeleted",
                    "A contact member cannot be deleted. Delete the contact thread instead.",
                    DomainErrorType.Validation);

            public static DomainError PlaceholderMemberNotFound() =>
                new(
                    "ContactThread.PlaceholderMemberNotFound",
                    "The contact does not contain an available placeholder member.");

            public static DomainError RequiresTwoProfileMembers() =>
                new(
                    "ContactThread.RequiresTwoProfileMembers",
                    "A contact with user must contain exactly two profile members.");

            public static DomainError ProfileIsNotMember(Guid profileId) =>
                new(
                    "ContactThread.ProfileIsNotMember",
                    $"Profile {profileId} is not an active member of this contact.");

            public static DomainError OtherMemberNotFound() =>
                new(
                    "ContactThread.OtherMemberNotFound",
                    "The other contact member was not found.");
        }
    }
}
