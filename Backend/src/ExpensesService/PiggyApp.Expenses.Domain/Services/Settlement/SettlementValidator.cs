using PiggyApp.Backend.Shared.Domain.Results;
using PiggyApp.Backend.Shared.Domain.ValueObjects;
using PiggyApp.Expenses.Domain.Errors;
using PiggyApp.Expenses.Domain.ValueObjects;

namespace PiggyApp.Expenses.Domain.Services.Settlement;

public static class SettlementValidator
{
    public static DomainResult Validate(
        string threadCurrencyCode, out CurrencyCode? validCurrencyCode,
        decimal amountThreadCurrency, out Amount? validAmount,
        Guid threadId,
        Guid fromThreadMemberId,
        Guid toThreadMemberId,
        Guid recorderByThreadMemberId)
    {
        validCurrencyCode = null;
        validAmount = null;

        if (threadId == Guid.Empty)
            return DomainResult.Failure(DomainErrors.Settlement.ThreadIdRequired());

        var createThreadCurrencyCodeResult = CurrencyCode.Create(threadCurrencyCode);
        if (createThreadCurrencyCodeResult.IsFailure)
            return DomainResult.Failure(createThreadCurrencyCodeResult.Error!);
        validCurrencyCode = createThreadCurrencyCodeResult.Value;

        if (fromThreadMemberId == Guid.Empty)
            return DomainResult.Failure(DomainErrors.Settlement.FromThreadMemberIdRequired());

        if (toThreadMemberId == Guid.Empty)
            return DomainResult.Failure(DomainErrors.Settlement.ToThreadMemberIdRequired());

        if (recorderByThreadMemberId == Guid.Empty)
            return DomainResult.Failure(DomainErrors.Settlement.RecordedByThreadMemberIdRequired());

        if (amountThreadCurrency <= 0)
            return DomainResult.Failure(DomainErrors.Settlement.AmountMustBeGreaterThanZero());

        var amountResult = Amount.Create(amountThreadCurrency);
        if (amountResult.IsFailure)
            return DomainResult.Failure(amountResult.Error!);
        validAmount = amountResult.Value;

        return DomainResult.Success();
    }
}