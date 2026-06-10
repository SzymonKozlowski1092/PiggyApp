using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record ThreadMemberDisplayName
    {
        public const int MinLength = 2;
        public const int MaxLength = 80;

        public string Value { get; private init; } = null!;

        private ThreadMemberDisplayName()
        {
        }

        private ThreadMemberDisplayName(string value)
        {
            Value = value;
        }

        public static DomainResult<ThreadMemberDisplayName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ThreadMemberDisplayName>.Failure(
                    DomainErrors.ThreadMemberDisplayName.Required());
            }

            value = value.Trim();

            if (value.Length < MinLength)
            {
                return DomainResult<ThreadMemberDisplayName>.Failure(
                    DomainErrors.ThreadMemberDisplayName.TooShort());
            }

            if (value.Length > MaxLength)
            {
                return DomainResult<ThreadMemberDisplayName>.Failure(
                    DomainErrors.ThreadMemberDisplayName.TooLong());
            }

            if (value.Any(char.IsControl))
            {
                return DomainResult<ThreadMemberDisplayName>.Failure(
                    DomainErrors.ThreadMemberDisplayName.InvalidCharacters());
            }

            return DomainResult<ThreadMemberDisplayName>.Success(new ThreadMemberDisplayName(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
