namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent
{
    using PiggyApp.Backend.Shared.Domain.Results;
    using PiggyApp.Expenses.Domain.Errors;

    public sealed record ExpenseEventName
    {
        public const int MaxLength = 25;

        public string Value { get; private init; } = null!;

        private ExpenseEventName() { }

        private ExpenseEventName(string value)
        {
            Value = value;
        }

        public static DomainResult<ExpenseEventName> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ExpenseEventName>.Failure(
                    DomainErrors.ExpenseEventName.Required());
            }

            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<ExpenseEventName>.Failure(
                    DomainErrors.ExpenseEventName.TooLong());
            }

            return DomainResult<ExpenseEventName>.Success(
                new ExpenseEventName(value));
        }

        public override string ToString() => Value;
    }
}
