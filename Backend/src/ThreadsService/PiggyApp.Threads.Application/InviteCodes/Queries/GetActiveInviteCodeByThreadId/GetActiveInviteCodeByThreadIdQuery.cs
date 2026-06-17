using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;

namespace PiggyApp.Threads.Application.InviteCodes.Queries.GetActiveInviteCodeByThreadId
{
    public sealed record GetActiveInviteCodeByThreadIdQuery(Guid ThreadId) : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
