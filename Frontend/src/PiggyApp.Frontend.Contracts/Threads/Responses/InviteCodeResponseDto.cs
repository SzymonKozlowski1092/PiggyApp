namespace PiggyApp.Frontend.Contracts.Threads.Responses;

public sealed record InviteCodeResponseDto(
    Guid Id,
    string Code,
    Guid? ThreadId,
    Guid CreatedByProfileId,
    string? CurrencyCode);
