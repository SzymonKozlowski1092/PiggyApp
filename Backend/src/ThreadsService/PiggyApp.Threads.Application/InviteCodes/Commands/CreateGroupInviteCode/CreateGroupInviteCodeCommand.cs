using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateGroupInviteCode
{
    public sealed record CreateGroupInviteCodeCommand(
        Guid GroupThreadId) : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
