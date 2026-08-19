using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem
{
    public sealed class ExpenseItemName
    {
        public const int MaxLength = 200;

        public string Value { get; private set; } = string.Empty;

        private ExpenseItemName(string value) { Value = value; }

        public static DomainResult<ExpenseItemName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ExpenseItemName>.Failure(
                    DomainErrors.ExpenseItemName.Required());
            }
            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<ExpenseItemName>.Failure(
                    DomainErrors.ExpenseItemName.TooLong());
            }

            return DomainResult<ExpenseItemName>.Success(new ExpenseItemName(value));
        }

        public override string ToString() => Value;
        public static implicit operator string(ExpenseItemName expenseItemName) => expenseItemName.Value;

        public override bool Equals(object? obj)
        {
            if (obj is ExpenseItemName other)
            {
                return Value == other.Value;
            }
            return false;
        }

        public override int GetHashCode() => Value.GetHashCode();
    }
}
