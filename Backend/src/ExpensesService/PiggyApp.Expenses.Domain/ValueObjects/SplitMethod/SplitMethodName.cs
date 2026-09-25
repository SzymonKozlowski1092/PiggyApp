using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects.SplitMethod
{
    public sealed record SplitMethodName
    {
        public const int MaxLength = 25;

        public string Value { get; private init; } = null!;

        private SplitMethodName() { }

        private SplitMethodName(string value)
        {
            Value = value;
        }

        public static DomainResult<SplitMethodName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<SplitMethodName>.Failure(
                    DomainErrors.SplitMethodName.Required());
            }

            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<SplitMethodName>.Failure(
                    DomainErrors.SplitMethodName.TooLong());
            }

            return DomainResult<SplitMethodName>.Success(
                new SplitMethodName(value));
        }

        public override string ToString() => Value;
    }
}
