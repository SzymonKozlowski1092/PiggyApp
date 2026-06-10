using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record ThreadName
    {
        public const int MinLength = 2;
        public const int MaxLength = 100;

        public string Value { get; private init; } = null!;

        private ThreadName()
        {
        }

        private ThreadName(string value)
        {
            Value = value;
        }

        public static DomainResult<ThreadName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ThreadName>.Failure(
                    DomainErrors.ThreadName.Required());
            }

            value = value.Trim();

            if (value.Length < MinLength)
            {
                return DomainResult<ThreadName>.Failure(
                    DomainErrors.ThreadName.TooShort());
            }

            if (value.Length > MaxLength)
            {
                return DomainResult<ThreadName>.Failure(
                    DomainErrors.ThreadName.TooLong());
            }

            if (value.Any(char.IsControl))
            {
                return DomainResult<ThreadName>.Failure(
                    DomainErrors.ThreadName.InvalidCharacters());
            }

            return DomainResult<ThreadName>.Success(new ThreadName(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
