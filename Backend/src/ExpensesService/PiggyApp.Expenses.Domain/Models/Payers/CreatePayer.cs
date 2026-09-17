using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Expenses.Domain.Errors;

namespace PiggyApp.Expenses.Domain.Models.Payers
{
    public sealed record CreatePayer(
        Guid ThreadMemberId,
        decimal AmountPaidOriginalCurrency)
    {
        public const int AmountScale = 4;
        public const decimal MaxAmount = 999_999_999_999_999.9999m;

        public DomainResult Validate()
        {
            if (ThreadMemberId == default)
                return DomainResult.Failure(DomainErrors.ExpensePayer.ThreadMemberIdRequired());

            if (AmountPaidOriginalCurrency <= 0)
                return DomainResult.Failure(DomainErrors.ExpensePayer.AmountPaidMustBeGreaterThanZero());

            if (AmountPaidOriginalCurrency > MaxAmount)
                return DomainResult.Failure(DomainErrors.ExpensePayer.AmountPaidOutOfRange());

            if (decimal.Round(AmountPaidOriginalCurrency, AmountScale) != AmountPaidOriginalCurrency)
                return DomainResult.Failure(DomainErrors.ExpensePayer.AmountPaidTooManyFractionalDigits());

            return DomainResult.Success();
        }
    }
}
