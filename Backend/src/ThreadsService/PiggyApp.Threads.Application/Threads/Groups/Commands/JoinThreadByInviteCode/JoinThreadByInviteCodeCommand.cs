using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.JoinThreadByInviteCode
{
    public sealed record JoinThreadByInviteCodeCommand(
        string InviteCode) : IRequest<ApplicationResult>;
}
