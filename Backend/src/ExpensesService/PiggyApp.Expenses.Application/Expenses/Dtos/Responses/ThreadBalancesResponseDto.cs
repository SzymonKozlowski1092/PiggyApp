namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses;

public sealed record ThreadBalancesResponseDto(
    Guid ThreadId,
    string CurrencyCode,
    List<MemberBalanceResponseDto> Members);
