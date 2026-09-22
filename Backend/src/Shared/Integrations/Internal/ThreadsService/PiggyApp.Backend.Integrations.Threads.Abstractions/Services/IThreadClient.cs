using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Services;

public interface IThreadClient
{
    Task<ApplicationResult<ThreadDetailsResponseDto>> GetThreadByIdAsync(
        Guid threadId, string accessToken, CancellationToken ct);
}