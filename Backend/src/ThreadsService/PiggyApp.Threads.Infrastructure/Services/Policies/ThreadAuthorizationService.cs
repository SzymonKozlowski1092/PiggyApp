using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Services.Policies
{
    internal sealed class ThreadAuthorizationService(ThreadsDbContext dbContext)
        : IThreadAuthorizationService
    {
        public async Task<ApplicationResult> RequireMembershipAsync(
            Guid threadId,
            Guid profileId,
            CancellationToken cancellationToken = default)
        {
            var isMember = await dbContext.ThreadMembers.AnyAsync(
                member =>
                    member.ThreadId == threadId &&
                    member.ProfileId == profileId &&
                    member.LeftAt == null &&
                    member.DeletedAt == null,
                cancellationToken);

            return isMember
                ? ApplicationResult.Success()
                : ApplicationResult.Failure(
                    new Forbidden("You are not a member of this thread."));
        }

        public async Task<ApplicationResult> RequireAnyRoleAsync(
            Guid threadId,
            Guid profileId,
            IReadOnlyCollection<int> allowedRoleIds,
            CancellationToken cancellationToken = default)
        {
            var member = await dbContext.ThreadMembers.SingleOrDefaultAsync(
                item =>
                    item.ThreadId == threadId &&
                    item.ProfileId == profileId &&
                    item.LeftAt == null &&
                    item.DeletedAt == null,
                cancellationToken);

            if (member is null)
            {
                return ApplicationResult.Failure(
                    new Forbidden("You are not a member of this thread."));
            }

            return allowedRoleIds.Contains(member.RoleId)
                ? ApplicationResult.Success()
                : ApplicationResult.Failure(
                    new Forbidden("You do not have permission to perform this operation."));
        }
    }
}
