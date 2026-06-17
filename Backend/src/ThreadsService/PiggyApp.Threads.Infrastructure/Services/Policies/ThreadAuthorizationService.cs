using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Infrastructure.Persistance;

namespace PiggyApp.Threads.Infrastructure.Services.Policies
{
    internal sealed class ThreadAuthorizationService(ThreadsDbContext dbContext) : IThreadAuthorizationService
    {
        public async Task<ApplicationResult> RequireAnyRoleAsync(
            Guid threadId,
            Guid profileId,
            IReadOnlyCollection<int> allowedRoleIds,
            CancellationToken ct = default)
        {
            var member = await dbContext.ThreadMembers
                .SingleOrDefaultAsync(tm =>
                    tm.DeletedAt == null &&
                    tm.ThreadId == threadId &&
                    tm.ProfileId == profileId, ct);

            if (member is null)
            {
                return ApplicationResult.Failure(new Forbidden("You are not a member of this thread."));
            }

            if (!allowedRoleIds.Contains(member.RoleId))
            {
                return ApplicationResult.Failure(new Forbidden("You do not have permission to perform this operation."));
            }

            return ApplicationResult.Success();
        }
    }
}
