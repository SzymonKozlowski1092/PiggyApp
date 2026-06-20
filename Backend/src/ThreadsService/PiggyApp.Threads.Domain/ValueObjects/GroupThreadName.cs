using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record GroupThreadName
    {
        public const int MinLength = 2;
        public const int MaxLength = 100;

        public string Value { get; private init; } = null!;

        private GroupThreadName()
        {
        }

        private GroupThreadName(string value)
        {
            Value = value;
        }

        public static DomainResult<GroupThreadName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<GroupThreadName>.Failure(
                    DomainErrors.GroupThreadName.Required());
            }

            value = value.Trim();

            if (value.Length < MinLength)
            {
                return DomainResult<GroupThreadName>.Failure(
                    DomainErrors.GroupThreadName.TooShort());
            }

            if (value.Length > MaxLength)
            {
                return DomainResult<GroupThreadName>.Failure(
                    DomainErrors.GroupThreadName.TooLong());
            }

            if (value.Any(char.IsControl))
            {
                return DomainResult<GroupThreadName>.Failure(
                    DomainErrors.GroupThreadName.InvalidCharacters());
            }

            return DomainResult<GroupThreadName>.Success(new GroupThreadName(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
