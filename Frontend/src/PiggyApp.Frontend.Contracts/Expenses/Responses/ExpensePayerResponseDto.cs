namespace PiggyApp.Frontend.Contracts.Expenses.Responses;

public sealed record ExpensePayerResponseDto(
    Guid ExpenseId, Guid ThreadMemberId,
    decimal AmountPaidOriginalCurrency, decimal AmountPaidThreadCurrency);

