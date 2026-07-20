using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.Results.Errors;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects
{
    public sealed record Money
    {
        public const int Scale = 4;
        public const decimal MaxAmount = 999_999_999_999_999.9999m;
        public const decimal MinAmount = -MaxAmount;

        public decimal Amount { get; private init; }
        public CurrencyCode Currency { get; private init; } = null!;

        public bool IsZero => Amount == 0m;
        public bool IsPositive => Amount > 0m;
        public bool IsNegative => Amount < 0m;

        private Money() { }

        private Money(decimal amount, CurrencyCode currency)
        {
            Amount = amount;
            Currency = currency;
        }

        public static DomainResult<Money> Create(
            decimal amount,
            CurrencyCode? currency)
        {
            if (currency is null)
            {
                return DomainResult<Money>.Failure(
                    DomainErrors.Money.CurrencyRequired());
            }

            if (amount is < MinAmount or > MaxAmount)
            {
                return DomainResult<Money>.Failure(
                    DomainErrors.Money.AmountOutOfRange());
            }

            if (decimal.Round(amount, Scale) != amount)
            {
                return DomainResult<Money>.Failure(
                    DomainErrors.Money.TooManyFractionalDigits());
            }

            return DomainResult<Money>.Success(
                new Money(amount, currency));
        }

        public DomainResult<Money> Add(Money? other)
        {
            var validationResult = ValidateOperand(other);

            if (validationResult is not null)
            {
                return DomainResult<Money>.Failure(validationResult);
            }

            try
            {
                return Create(
                    checked(Amount + other!.Amount),
                    Currency);
            }
            catch (OverflowException)
            {
                return DomainResult<Money>.Failure(
                    DomainErrors.Money.AmountOutOfRange());
            }
        }

        public DomainResult<Money> Subtract(Money? other)
        {
            var validationResult = ValidateOperand(other);

            if (validationResult is not null)
            {
                return DomainResult<Money>.Failure(validationResult);
            }

            try
            {
                return Create(
                    checked(Amount - other!.Amount),
                    Currency);
            }
            catch (OverflowException)
            {
                return DomainResult<Money>.Failure(
                    DomainErrors.Money.AmountOutOfRange());
            }
        }

        public DomainResult<Money> Multiply(
            decimal multiplier,
            MidpointRounding rounding = MidpointRounding.ToEven)
        {
            try
            {
                var calculatedAmount = checked(Amount * multiplier);

                var roundedAmount = decimal.Round(
                    calculatedAmount,
                    Scale,
                    rounding);

                return Create(roundedAmount, Currency);
            }
            catch (OverflowException)
            {
                return DomainResult<Money>.Failure(
                    DomainErrors.Money.AmountOutOfRange());
            }
        }

        public Money Negate() => new Money(-Amount, Currency);

        private DomainError? ValidateOperand(Money? other)
        {
            if (other is null)
            {
                return DomainErrors.Money.OperandRequired();
            }

            if (Currency != other.Currency)
            {
                return DomainErrors.Money.CurrencyMismatch(
                    Currency.Value,
                    other.Currency.Value);
            }

            return null;
        }

        public override string ToString() => $"{Amount:F4} {Currency.Value}";
    }
}