using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using System.Runtime.InteropServices;

namespace PiggyApp.Expenses.Domain.ValueObjects
{
    public sealed class FxRate
    {
        public const int Precision = 18;
        public const int Scale = 8;
        public const decimal MaxValue = 9_999_999_999.99999999m;
        public const decimal MinValue = 0.00000001m;

        public static FxRate Default { get; } = new FxRate(1m);

        public decimal Value { get; private set; }

        private FxRate(decimal fxRate) { Value = fxRate; }

        public static DomainResult<FxRate> Create(decimal value)
        {
            if (value <= 0 || value > MaxValue || decimal.Round(value, Scale) != value)
                return DomainResult<FxRate>.Failure(DomainErrors.Expense.InvalidFxRate());
            return DomainResult<FxRate>.Success(new FxRate(value));
        }

        public override bool Equals(object? obj)
        {
            if (obj is FxRate other)
                return Value == other.Value;
            return false;
        }

        public override int GetHashCode() => Value.GetHashCode();
    }
}
