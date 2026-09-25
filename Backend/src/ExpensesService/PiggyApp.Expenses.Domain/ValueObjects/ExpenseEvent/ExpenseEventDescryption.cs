namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseEvent
{
    using PiggyApp.Backend.Shared.Domain.Results;
    using PiggyApp.Expenses.Domain.Errors;

    public sealed record ExpenseEventDescryption
    {
        public const int MaxLength = 200;

        public string Value { get; private init; } = null!;

        private ExpenseEventDescryption() { }

        private ExpenseEventDescryption(string value)
        {
            Value = value;
        }

        public static DomainResult<ExpenseEventDescryption> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<ExpenseEventDescryption>.Failure(
                    DomainErrors.ExpenseEventDescryption.Required());
            }

            value = value.Trim();

            if (value.Length > MaxLength)
            {
                return DomainResult<ExpenseEventDescryption>.Failure(
                    DomainErrors.ExpenseEventDescryption.TooLong());
            }

            return DomainResult<ExpenseEventDescryption>.Success(
                new ExpenseEventDescryption(value));
        }

        public override string ToString() => Value;
    }
}
