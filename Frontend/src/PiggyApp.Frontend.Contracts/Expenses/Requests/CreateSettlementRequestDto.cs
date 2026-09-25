namespace PiggyApp.Frontend.Contracts.Expenses.Requests;

public sealed record CreateSettlementRequestDto(
    Guid FromThreadMemberId, Guid ToThreadMemberId,
    Guid RecordedByThreadMemberId, decimal Amount);

