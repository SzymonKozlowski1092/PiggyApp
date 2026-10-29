namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread;

public sealed record ThreadParticipantResponseDto(
    Guid ThreadMemberId,
    string DisplayName,
    Guid? ProfileId,
    bool IsActive);
