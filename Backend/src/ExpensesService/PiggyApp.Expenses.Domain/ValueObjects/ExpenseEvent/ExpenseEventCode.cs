namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent
{
    using PiggyApp.Backend.Shared.Domain.Results;
    using PiggyApp.Expenses.Domain.Errors;

    public sealed record ExpenseEventCode
    {
        public const int MaxLength = 5;

        public string Value { get; private init; } = null!;

        private ExpenseEventCode() { }

        private ExpenseEventCode(string value)
        {
            Value = value;
        }

        public static DomainResult<ExpenseEventCode> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ExpenseEventCode>.Failure(
                    DomainErrors.ExpenseEventCode.Required());
            }

            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<ExpenseEventCode>.Failure(
                    DomainErrors.ExpenseEventCode.TooLong());
            }

            return DomainResult<ExpenseEventCode>.Success(
                new ExpenseEventCode(value));
        }

        public override string ToString() => Value;
    }
}
