namespace PiggyApp.Expenses.Application.Expenses.Dtos.Responses
{
    public sealed record MemberBalanceResponseDto(
        Guid ThreadMemberId,
        string? DisplayName,
        Guid? ProfileId,
        bool IsActive,
        decimal Balance);
}
