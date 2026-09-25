namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;

public sealed record ThreadParticipantResponseDto(
    Guid ThreadMemberId,
    string DisplayName,
    Guid? ProfileId,
    bool IsActive);
