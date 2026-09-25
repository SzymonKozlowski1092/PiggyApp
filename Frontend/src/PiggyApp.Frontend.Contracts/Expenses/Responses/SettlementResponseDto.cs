namespace PiggyApp.Frontend.Contracts.Expenses.Responses;

public sealed record SettlementResponseDto(
    Guid Id, Guid ThreadId, string CurrencyCode,
    Guid FromThreadMemberId, Guid ToThreadMemberId,
    Guid RecordedByThreadMemberId, decimal Amount, DateTimeOffset CreatedAt);

