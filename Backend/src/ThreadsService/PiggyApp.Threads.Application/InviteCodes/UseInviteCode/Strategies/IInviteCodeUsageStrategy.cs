using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode.Strategies
{
    internal interface IInviteCodeUsageStrategy
    {
        ThreadTypeFilter SupportedThreadType { get; }

        Task<ApplicationResult> UseAsync(
            InviteCode inviteCode,
            Guid profileId,
            DateTimeOffset now,
            CancellationToken cancellationToken);
    }
}
