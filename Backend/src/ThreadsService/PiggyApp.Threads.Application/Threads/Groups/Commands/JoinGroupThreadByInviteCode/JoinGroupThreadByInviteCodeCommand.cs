using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.JoinGroupThreadByInviteCode
{
    public sealed record JoinGroupThreadByInviteCodeCommand(
        string InviteCode) : IRequest<ApplicationResult>;
}
