using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;
using PiggyApp.UserProfile.Domain.ValueObjects;

namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class Profile
    {
        public Guid UserId { get; private set; }

        public Username Username { get; private set; } = null!;
        public AvatarUrl? AvatarUrl { get; private set; }

        private Profile() { }

        private Profile(Guid userId, Username username, AvatarUrl? avatarUrl)
        {
            UserId = userId;
            Username = username;
            AvatarUrl = avatarUrl;
        }

        public static DomainResult<Profile> Create(
            Guid userId,
            string username,
            string? avatarUrl = null)
        {
            if (userId == Guid.Empty)
            {
                return DomainResult<Profile>.Failure(
                    DomainErrors.Profile.UserIdRequired());
            }
            if(username is null)
            {
                return DomainResult<Profile>.Failure(DomainErrors.Profile.UsernameRequired());
            }

            var usernameResult = Username.Create(username);
            if (usernameResult.IsFailure)
            {
                return DomainResult<Profile>.Failure(
                    DomainErrors.Profile.UsernameValidationError(usernameResult.Error!));
            }

            AvatarUrl? avatarUrlValue = null;

            if (!string.IsNullOrWhiteSpace(avatarUrl))
            {
                var avatarUrlResult = AvatarUrl.Create(avatarUrl);

                if (avatarUrlResult.IsFailure)
                {
                    return DomainResult<Profile>.Failure(
                        DomainErrors.Profile.AvatarUrlValidationError(avatarUrlResult.Error!));
                }

                avatarUrlValue = avatarUrlResult.Value!;
            }

            return DomainResult<Profile>.Success(
                new Profile(userId, usernameResult.Value!, avatarUrlValue));
        }

        public DomainResult<Profile> ChangeUsername(string username)
        {
            var usernameResult = Username.Create(username);
            if (usernameResult.IsFailure)
            {
                return DomainResult<Profile>.Failure(
                    DomainErrors.Profile.UsernameValidationError(usernameResult.Error!));
            }

            Username = usernameResult.Value!;

            return DomainResult<Profile>.Success(this);
        }

        public DomainResult<Profile> ChangeAvatarUrl(string? avatarUrl)
        {
            if (string.IsNullOrWhiteSpace(avatarUrl))
            {
                AvatarUrl = null;
                return DomainResult<Profile>.Success(this);
            }

            var avatarUrlResult = AvatarUrl.Create(avatarUrl);
            if (avatarUrlResult.IsFailure)
            {
                return DomainResult<Profile>.Failure(
                    DomainErrors.Profile.AvatarUrlValidationError(avatarUrlResult.Error!));
            }

            AvatarUrl = avatarUrlResult.Value!;

            return DomainResult<Profile>.Success(this);
        }

        public void RemoveAvatar()
        {
            AvatarUrl = null;
        }
    }
}