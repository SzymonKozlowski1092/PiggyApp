namespace PiggyApp.Threads.Application.Threads.Dtos;

public sealed record ThreadParticipantsResponseDto(
    Guid ThreadId,
    string CurrencyCode,
    List<ThreadParticipantResponseDto> Members);
