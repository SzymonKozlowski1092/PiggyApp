namespace PiggyApp.Frontend.Contracts.Expenses.Responses;

public sealed record ThreadBalancesResponseDto(
    Guid ThreadId, string CurrencyCode, List<MemberBalanceResponseDto> Members);

public sealed record MemberBalanceResponseDto(
    Guid ThreadMemberId, string? DisplayName, Guid? ProfileId,
    bool IsActive, decimal Balance);

