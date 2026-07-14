using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode
{
    public sealed record UseInviteCodeCommand(string InviteCode)
        : IRequest<ApplicationResult>;
}
