using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;

namespace PiggyApp.UserProfile.Domain.ValueObjects
{
    public sealed record Username
    {
        public string Value { get; private init; } = null!;

        private Username() { }

        private Username(string value)
        {
            Value = value;
        }

        public static DomainResult<Username> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<Username>.Failure(
                    DomainErrors.Profile.UsernameRequired());
            }

            value = value.Trim();

            if (value.Length < 3)
            {
                return DomainResult<Username>.Failure(
                    DomainErrors.Username.UsernameTooShort());
            }

            if (value.Length > 50)
            {
                return DomainResult<Username>.Failure(
                    DomainErrors.Username.UsernameTooLong());
            }

            return DomainResult<Username>.Success(new Username(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}