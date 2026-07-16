namespace PiggyApp.Threads.Application.InviteCodes.Dtos
{
    public sealed record InviteCodeResponseDto(
        Guid Id,
        string Code,
        Guid? ThreadId,
        Guid CreatedByProfileId,
        string? CurrencyCode);
}
