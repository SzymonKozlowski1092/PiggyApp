using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos;

namespace PiggyApp.Threads.Application.InviteCodes.GetActiveContactInviteCode
{
    public sealed record GetActiveContactInviteCodeQuery
        : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
