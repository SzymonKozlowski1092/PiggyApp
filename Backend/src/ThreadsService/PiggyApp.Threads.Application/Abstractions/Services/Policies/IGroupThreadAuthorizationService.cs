using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Abstractions.Services.Policies
{
    public interface IGroupThreadAuthorizationService
    {
        Task<ApplicationResult> RequireAnyRoleAsync(
            Guid groupThreadId,
            Guid userId,
            IReadOnlyCollection<int> allowedRoleIds,
            CancellationToken cancellationToken = default);
    }
}
