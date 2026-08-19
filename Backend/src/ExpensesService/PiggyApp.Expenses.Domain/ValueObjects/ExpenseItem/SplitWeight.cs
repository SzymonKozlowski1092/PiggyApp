using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects.ExpenseItem
{
    public sealed record SplitWeight
    {
        public const int Scale = 6;

        public decimal Value { get; private init; }

        private SplitWeight(decimal value) { Value = value; }

        public static DomainResult<SplitWeight> Create(decimal value)
        {
            if (value <= 0m)
            {
                return DomainResult<SplitWeight>.Failure(DomainErrors.SplitWeight.Invalid());
            }

            return DomainResult<SplitWeight>.Success(new SplitWeight(value));
        }
    }
}
