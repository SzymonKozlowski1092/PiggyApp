using MediatR;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;

namespace PiggyApp.Threads.Application.InviteCodes.Queries.GetActiveGroupInviteCode
{
    public sealed record GetActiveGroupInviteCodeQuery(Guid GroupThreadId) : IRequest<ApplicationResult<InviteCodeResponseDto>>;
}
