using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;
using System.Security.Cryptography;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record InviteCodeValue
    {
        public const int Length = 8;

        private const string AllowedCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public string Value { get; private init; } = null!;

        private InviteCodeValue()
        {
        }

        private InviteCodeValue(string value)
        {
            Value = value;
        }

        public static InviteCodeValue Generate()
        {
            var value = RandomNumberGenerator.GetString(AllowedCharacters, Length);
            return new InviteCodeValue(value);
        }

        public static DomainResult<InviteCodeValue> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<InviteCodeValue>.Failure(
                    DomainErrors.InviteCodeValue.Required());
            }

            value = value.Trim().ToUpperInvariant();

            if (value.Length != Length)
            {
                return DomainResult<InviteCodeValue>.Failure(
                    DomainErrors.InviteCodeValue.InvalidLength());
            }

            if (value.Any(@char => !AllowedCharacters.Contains(@char)))
            {
                return DomainResult<InviteCodeValue>.Failure(
                    DomainErrors.InviteCodeValue.InvalidCharacters());
            }

            return DomainResult<InviteCodeValue>.Success(new InviteCodeValue(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
