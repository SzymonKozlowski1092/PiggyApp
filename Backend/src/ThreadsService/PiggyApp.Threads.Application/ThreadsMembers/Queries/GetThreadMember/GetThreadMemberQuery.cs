using MediatR;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;

namespace PiggyApp.Threads.Application.ThreadsMembers.Queries.GetThreadMember
{
    public sealed record GetThreadMemberQuery(
        Guid ThreadId, 
        Guid ProfileId) 
        : IRequest<ApplicationResult<ThreadMemberResponseDto>>;
}
