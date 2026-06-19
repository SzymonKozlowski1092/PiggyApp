using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Services.Policies
{
    internal sealed class GroupThreadAuthorizationService(ThreadsDbContext dbContext) : IGroupThreadAuthorizationService
    {
        public async Task<ApplicationResult> RequireAnyRoleAsync(
            Guid groupThreadId,
            Guid profileId,
            IReadOnlyCollection<int> allowedRoleIds,
            CancellationToken cancellationToken = default)
        {
            var member = await dbContext.GroupThreadMembers
                .SingleOrDefaultAsync(groupMember =>
                    groupMember.DeletedAt == null &&
                    groupMember.GroupThreadId == groupThreadId &&
                    groupMember.ProfileId == profileId,
                    cancellationToken);

            if (member is null)
            {
                return ApplicationResult.Failure(new Forbidden("You are not a member of this group thread."));
            }

            if (!allowedRoleIds.Contains(member.RoleId))
            {
                return ApplicationResult.Failure(new Forbidden("You do not have permission to perform this operation."));
            }

            return ApplicationResult.Success();
        }
    }
}
