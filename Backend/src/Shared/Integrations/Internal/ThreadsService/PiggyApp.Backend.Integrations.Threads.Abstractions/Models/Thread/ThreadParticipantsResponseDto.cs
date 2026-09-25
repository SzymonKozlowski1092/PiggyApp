namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;

public sealed record ThreadParticipantsResponseDto(
    Guid ThreadId,
    string CurrencyCode,
    List<ThreadParticipantResponseDto> Members);
