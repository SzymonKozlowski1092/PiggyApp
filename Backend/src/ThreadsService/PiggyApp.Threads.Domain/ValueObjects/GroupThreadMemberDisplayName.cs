using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.Threads.Domain.Errors;

namespace PiggyApp.Threads.Domain.ValueObjects
{
    public sealed record GroupThreadMemberDisplayName
    {
        public const int MinLength = 2;
        public const int MaxLength = 80;

        public string Value { get; private init; } = null!;

        private GroupThreadMemberDisplayName()
        {
        }

        private GroupThreadMemberDisplayName(string value)
        {
            Value = value;
        }

        public static DomainResult<GroupThreadMemberDisplayName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<GroupThreadMemberDisplayName>.Failure(
                    DomainErrors.GroupThreadMemberDisplayName.Required());
            }

            value = value.Trim();

            if (value.Length < MinLength)
            {
                return DomainResult<GroupThreadMemberDisplayName>.Failure(
                    DomainErrors.GroupThreadMemberDisplayName.TooShort());
            }

            if (value.Length > MaxLength)
            {
                return DomainResult<GroupThreadMemberDisplayName>.Failure(
                    DomainErrors.GroupThreadMemberDisplayName.TooLong());
            }

            if (value.Any(char.IsControl))
            {
                return DomainResult<GroupThreadMemberDisplayName>.Failure(
                    DomainErrors.GroupThreadMemberDisplayName.InvalidCharacters());
            }

            return DomainResult<GroupThreadMemberDisplayName>.Success(new GroupThreadMemberDisplayName(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
