using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Models.Payers
{
    public sealed record CreatePayer(
        Guid ThreadMemberId,
        decimal AmountPaidOriginalCurrency)
    {
        public const int AmountScale = Amount.Scale;
        public const decimal MaxAmount = Amount.MaxValue;

        public DomainResult<Amount> Validate(int originalCurrencyPrecision)
        {
            if (ThreadMemberId == Guid.Empty)
                return DomainResult<Amount>.Failure(DomainErrors.ExpensePayer.ThreadMemberIdRequired());

            if (AmountPaidOriginalCurrency <= 0)
                return DomainResult<Amount>.Failure(DomainErrors.ExpensePayer.AmountPaidMustBeGreaterThanZero());

            var amountResult = Amount.Create(AmountPaidOriginalCurrency, originalCurrencyPrecision);
            if (amountResult.IsSuccess)
                return amountResult;

            var error = amountResult.Error!;
            return DomainResult<Amount>.Failure(error.Code switch
            {
                "Amount.InvalidPrecision" => DomainErrors.CurrencySnapshot.InvalidPrecision(),
                "Amount.OutOfRange" => DomainErrors.ExpensePayer.AmountPaidOutOfRange(),
                "Amount.TooManyFractionalDigits" => DomainErrors.ExpensePayer.AmountPaidTooManyFractionalDigits(originalCurrencyPrecision),
                _ => error
            });
        }
    }
}
