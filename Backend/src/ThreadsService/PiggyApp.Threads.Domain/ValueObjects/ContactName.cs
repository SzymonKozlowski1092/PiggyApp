using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record ContactName
    {
        public const int MaxLength = 100;

        public string Value { get; private init; } = null!;

        private ContactName() { }

        private ContactName(string value)
        {
            Value = value;
        }

        public static DomainResult<ContactName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ContactName>.Failure(
                    DomainErrors.ContactName.Required());
            }

            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<ContactName>.Failure(
                    DomainErrors.ContactName.TooLong());
            }

            if (value.Any(char.IsControl))
            {
                return DomainResult<ContactName>.Failure(
                    DomainErrors.ContactName.InvalidCharacters());
            }

            return DomainResult<ContactName>.Success(new ContactName(value));
        }

        public override string ToString() => Value;
    }
}
