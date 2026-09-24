namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses
{
    public sealed record MemberBalanceResponseDto(
        Guid ThreadMemberId,
        decimal Balance);
}
