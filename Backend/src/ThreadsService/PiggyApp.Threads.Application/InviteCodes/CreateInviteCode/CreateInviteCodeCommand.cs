using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Constants;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode
{
    public sealed record CreateInviteCodeCommand(
        ThreadTypeFilter ThreadType,
        Guid? ThreadId,
        string? CurrencyCode)
        : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
