namespace PiggyApp.Threads.Application.InviteCodes.Dtos.Responses
{
    public sealed record InviteCodeResponseDto(
        Guid Id,
        string Code,
        Guid? GroupThreadId,
        Guid CreatedByProfileId,
        string? CurrencyCode);
}
