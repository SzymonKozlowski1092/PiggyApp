using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects.Expense
{
    public sealed class ExpenseName
    {
        public const int MaxLength = 200;

        public string Value { get; private set; } = string.Empty;

        private ExpenseName(string value) { Value = value; }

        public static DomainResult<ExpenseName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ExpenseName>.Failure(
                    DomainErrors.ExpenseName.Required());
            }
            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<ExpenseName>.Failure(
                    DomainErrors.ExpenseName.TooLong());
            }

            return DomainResult<ExpenseName>.Success(new ExpenseName(value));
        }

        public override string ToString() => Value;
        public static implicit operator string(ExpenseName expenseName) => expenseName.Value;

        public override bool Equals(object? obj)
        {
            if (obj is ExpenseName other)
            {
                return Value == other.Value;
            }
            return false;
        }

        public override int GetHashCode() => Value.GetHashCode();
    }
}
