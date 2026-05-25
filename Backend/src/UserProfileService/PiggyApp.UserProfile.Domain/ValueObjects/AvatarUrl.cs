using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;

namespace PiggyApp.UserProfile.Domain.ValueObjects
{
    public sealed record AvatarUrl
    {
        public string Value { get; private init; } = null!;

        private AvatarUrl() { }

        private AvatarUrl(string value)
        {
            Value = value;
        }

        public static DomainResult<AvatarUrl> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<AvatarUrl>.Failure(
                    DomainErrors.AvatarUrl.AvatarUrlInvalid());
            }

            value = value.Trim();

            if (value.Length > 3000)
            {
                return DomainResult<AvatarUrl>.Failure(
                    DomainErrors.AvatarUrl.AvatarUrlTooLong());
            }

            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            {
                return DomainResult<AvatarUrl>.Failure(
                    DomainErrors.AvatarUrl.AvatarUrlInvalid());
            }

            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                return DomainResult<AvatarUrl>.Failure(
                    DomainErrors.AvatarUrl.AvatarUrlInvalid());
            }

            return DomainResult<AvatarUrl>.Success(new AvatarUrl(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}