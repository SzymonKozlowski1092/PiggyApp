using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects
{
    public sealed record Amount
    {
        public const int Precision = 19;
        public const int Scale = 4;
        public const decimal MaxValue = 999_999_999_999_999.9999m;

        public static Amount Zero { get; } = new(0m);

        public decimal Value { get; }

        private Amount(decimal value) => Value = value;

        public static DomainResult<Amount> Create(decimal value) => Create(value, Scale);

        public static DomainResult<Amount> Create(decimal value, int currencyPrecision)
        {
            if (currencyPrecision is < CurrencySnapshot.MinPrecision or > CurrencySnapshot.MaxPrecision)
                return DomainResult<Amount>.Failure(DomainErrors.Amount.InvalidPrecision());

            if (value < 0m || value > MaxValue)
                return DomainResult<Amount>.Failure(DomainErrors.Amount.OutOfRange());

            if (decimal.Round(value, currencyPrecision) != value)
                return DomainResult<Amount>.Failure(DomainErrors.Amount.TooManyFractionalDigits(currencyPrecision));

            return DomainResult<Amount>.Success(value == 0m ? Zero : new Amount(value));
        }
    }
}
