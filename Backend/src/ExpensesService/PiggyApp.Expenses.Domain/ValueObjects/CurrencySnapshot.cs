using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.ValueObjects
{
    public sealed record CurrencySnapshot
    {
        public const int MinPrecision = 0;
        public const int MaxPrecision = 4;

        public CurrencyCode Code { get; }
        public int Precision { get; }

        private CurrencySnapshot(CurrencyCode code, int precision)
        {
            Code = code;
            Precision = precision;
        }

        public static DomainResult<CurrencySnapshot> Create(string code, int precision)
        {
            var codeResult = CurrencyCode.Create(code);
            if (codeResult.IsFailure)
                return DomainResult<CurrencySnapshot>.Failure(codeResult.Error!);

            if (precision is < MinPrecision or > MaxPrecision)
                return DomainResult<CurrencySnapshot>.Failure(DomainErrors.CurrencySnapshot.InvalidPrecision());

            return DomainResult<CurrencySnapshot>.Success(new CurrencySnapshot(codeResult.Value!, precision));
        }
    }
}
