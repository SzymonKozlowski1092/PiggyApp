using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.Thread;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;

public interface IThreadClient
{
    Task<ApplicationResult<ThreadPreviewResponseDto>> GetThreadPreviewAsync(
        Guid threadId, CancellationToken ct);

    Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(
        Guid threadId, CancellationToken ct);

    Task<ApplicationResult<ThreadParticipantsResponseDto>> GetThreadParticipantsAsync(
        Guid threadId, CancellationToken ct);
}
