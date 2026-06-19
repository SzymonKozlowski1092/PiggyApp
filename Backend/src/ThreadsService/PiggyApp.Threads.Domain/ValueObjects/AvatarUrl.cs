using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record AvatarUrl
    {
        public const int MaxLength = 3000;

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
                    DomainErrors.GroupThreadAvatarUrl.Required());
            }

            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<AvatarUrl>.Failure(
                    DomainErrors.GroupThreadAvatarUrl.TooLong());
            }

            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return DomainResult<AvatarUrl>.Failure(
                    DomainErrors.GroupThreadAvatarUrl.InvalidFormat());
            }

            return DomainResult<AvatarUrl>.Success(new AvatarUrl(value));
        }

        public override string ToString() => Value;
    }
}
