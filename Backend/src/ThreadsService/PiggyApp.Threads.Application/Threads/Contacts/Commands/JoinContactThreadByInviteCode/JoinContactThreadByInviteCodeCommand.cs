using MediatR;
using PiggyApp.Backend.Shared.Application.Results;

namespace PiggyApp.Threads.Application.Threads.Contacts.Commands.JoinContactThreadByInviteCode
{
    public sealed record JoinContactThreadByInviteCodeCommand(
        string InviteCode) : IRequest<ApplicationResult>;
}
