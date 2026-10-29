namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread;

public sealed record ThreadParticipantsResponseDto(
    Guid ThreadId,
    string CurrencyCode,
    List<ThreadParticipantResponseDto> Members);
