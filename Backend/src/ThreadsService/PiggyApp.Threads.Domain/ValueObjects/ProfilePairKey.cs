using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record ProfilePairKey
    {
        public const int Length = 65;

        public string Value { get; private init; } = null!;

        private ProfilePairKey() { }

        private ProfilePairKey(string value)
        {
            Value = value;
        }

        public static DomainResult<ProfilePairKey> Create(
            Guid firstProfileId,
            Guid secondProfileId)
        {
            if (firstProfileId == Guid.Empty || secondProfileId == Guid.Empty)
            {
                return DomainResult<ProfilePairKey>.Failure(
                    DomainErrors.ProfilePairKey.ProfileIdRequired());
            }

            if (firstProfileId == secondProfileId)
            {
                return DomainResult<ProfilePairKey>.Failure(
                    DomainErrors.ProfilePairKey.ProfilesMustBeDifferent());
            }

            var (lowerId, higherId) = firstProfileId.CompareTo(secondProfileId) < 0
                ? (firstProfileId, secondProfileId)
                : (secondProfileId, firstProfileId);

            return DomainResult<ProfilePairKey>.Success(
                new ProfilePairKey($"{lowerId:N}:{higherId:N}"));
        }

        public static DomainResult<ProfilePairKey> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ProfilePairKey>.Failure(
                    DomainErrors.ProfilePairKey.Required());
            }

            var parts = value.Split(':');
            if (parts.Length != 2 ||
                !Guid.TryParseExact(parts[0], "N", out var firstProfileId) ||
                !Guid.TryParseExact(parts[1], "N", out var secondProfileId))
            {
                return DomainResult<ProfilePairKey>.Failure(
                    DomainErrors.ProfilePairKey.InvalidFormat());
            }

            var canonicalKeyResult = Create(firstProfileId, secondProfileId);
            if (canonicalKeyResult.IsFailure)
            {
                return canonicalKeyResult;
            }

            if (!string.Equals(
                    canonicalKeyResult.Value!.Value,
                    value,
                    StringComparison.Ordinal))
            {
                return DomainResult<ProfilePairKey>.Failure(
                    DomainErrors.ProfilePairKey.NotCanonical());
            }

            return canonicalKeyResult;
        }

        public override string ToString() => Value;
    }
}
