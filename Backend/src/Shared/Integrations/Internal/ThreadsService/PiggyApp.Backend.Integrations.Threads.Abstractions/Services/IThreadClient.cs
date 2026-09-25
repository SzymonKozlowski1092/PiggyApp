using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;

public interface IThreadClient
{
    Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(
        Guid threadId, string accessToken, CancellationToken ct);

    Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(
        Guid threadId, string accessToken, CancellationToken ct);

    Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
        Guid threadId, string accessToken, CancellationToken ct);
}
