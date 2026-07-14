using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Abstractions.Services.Policies
{
    public interface IThreadAuthorizationService
    {
        Task<ApplicationResult> RequireMembershipAsync(
            Guid threadId,
            Guid profileId,
            CancellationToken cancellationToken = default);

        Task<ApplicationResult> RequireAnyRoleAsync(
            Guid threadId,
            Guid profileId,
            IReadOnlyCollection<int> allowedRoleIds,
            CancellationToken cancellationToken = default);
    }
}
