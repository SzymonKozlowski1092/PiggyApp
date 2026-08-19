using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects
{
    public sealed record Quantity
    {
        public const int Scale = 4;
        public const decimal MaxValue = 9_999_999_999.9999m;

        public decimal Value { get; private init; }

        private Quantity() { }

        private Quantity(decimal value)
        {
            Value = value;
        }

        public static DomainResult<Quantity> Create(decimal value)
        {
            if (value <= 0m)
            {
                return DomainResult<Quantity>.Failure(
                    DomainErrors.Quantity.MustBePositive());
            }

            if (value > MaxValue)
            {
                return DomainResult<Quantity>.Failure(
                    DomainErrors.Quantity.OutOfRange());
            }

            if (decimal.Round(value, Scale) != value)
            {
                return DomainResult<Quantity>.Failure(
                    DomainErrors.Quantity.TooManyFractionalDigits());
            }

            return DomainResult<Quantity>.Success(new Quantity(value));
        }

        public override string ToString() => Value.ToString();
    }
}
