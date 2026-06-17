using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateInviteCode
{
    public sealed record CreateInviteCodeCommand(
        Guid ThreadId) : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}