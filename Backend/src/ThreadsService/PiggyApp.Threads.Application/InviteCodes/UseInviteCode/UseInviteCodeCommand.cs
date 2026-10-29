using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode
{
    public sealed record UseInviteCodeCommand(string InviteCode)
        : IRequest<ApplicationResult>;
}
