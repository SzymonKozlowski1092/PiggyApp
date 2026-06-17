using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Abstractions.Services.Policies
{
    public interface IThreadAuthorizationService
    {
        Task<ApplicationResult> RequireAnyRoleAsync(
        Guid threadId,
        Guid userId,
        IReadOnlyCollection<int> allowedRoleIds,
        CancellationToken ct = default);
    }
}
