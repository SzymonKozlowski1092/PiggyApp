using PiggyApp.Shared.Utils.Domain.Errors;
using PiggyApp.Shared.Utils.Domain.Results;

namespace PiggyApp.Shared.Utils.Domain.ValueObjects
{
    public sealed record CurrencyCode
    {
        public const int Length = 3;

        public string Value { get; private init; } = null!;

        private CurrencyCode() { }

        private CurrencyCode(string value)
        {
            Value = value;
        }

        public static DomainResult<CurrencyCode> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DomainResult<CurrencyCode>.Failure(
                    DomainErrors.CurrencyCode.Required());
            }

            value = value.Trim().ToUpperInvariant();

            if (value.Length != Length)
            {
                return DomainResult<CurrencyCode>.Failure(
                    DomainErrors.CurrencyCode.InvalidLength());
            }

            if (value.Any(@char => @char is < 'A' or > 'Z'))
            {
                return DomainResult<CurrencyCode>.Failure(
                    DomainErrors.CurrencyCode.InvalidFormat());
            }

            return DomainResult<CurrencyCode>.Success(new CurrencyCode(value));
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
