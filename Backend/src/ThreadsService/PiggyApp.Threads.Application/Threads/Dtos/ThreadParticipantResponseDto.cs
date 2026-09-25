namespace PiggyApp.Threads.Application.Threads.Dtos;

public sealed record ThreadParticipantResponseDto(
    Guid ThreadMemberId,
    string DisplayName,
    Guid? ProfileId,
    bool IsActive);
