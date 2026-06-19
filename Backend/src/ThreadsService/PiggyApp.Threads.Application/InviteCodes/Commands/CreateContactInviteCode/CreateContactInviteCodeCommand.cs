using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateContactInviteCode
{
    public sealed record CreateContactInviteCodeCommand(
        string CurrencyCode) : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
