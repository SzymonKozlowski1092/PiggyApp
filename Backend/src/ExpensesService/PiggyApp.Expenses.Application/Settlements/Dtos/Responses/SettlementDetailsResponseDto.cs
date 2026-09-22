namespace PiggyApp.Expenses.Application.Settlements.Dtos.Responses;

public sealed record SettlementDetailsResponseDto(
    Guid Id,
    Guid ThreadId,
    string CurrencyCode,
    Guid FromThreadMemberId, 
    Guid ToThreadMemberId,
    Guid RecordedByThreadMemberId,
    decimal Amount,
    DateTimeOffset CreatedAt);