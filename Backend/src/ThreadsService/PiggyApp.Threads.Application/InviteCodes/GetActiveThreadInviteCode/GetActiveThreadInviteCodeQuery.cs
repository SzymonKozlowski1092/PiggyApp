using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos;

namespace PiggyApp.Threads.Application.InviteCodes.GetActiveThreadInviteCode
{
    public sealed record GetActiveThreadInviteCodeQuery(Guid ThreadId)
        : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
