using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Application.ThreadsMembers.Queries.GetThreadMember;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/{threadId:guid}")]
    public class ThreadMembersController(IMediator mediator) : ControllerBase
    {
        [HttpGet("member/{threadMemberId:guid}")]
        public async Task<ActionResult<ThreadMemberResponseDto>> GetThreadMemberAsync(
            [FromRoute] Guid threadId, [FromRoute] Guid threadMemberId, CancellationToken ct = default)
        {
            var getMemberResult = await mediator.Send(
                new GetThreadMemberQuery(threadId, threadMemberId), ct);

            return getMemberResult.IsSuccess ? 
                Ok(getMemberResult.Data) : 
                this.ToProblem<ThreadMemberResponseDto>(getMemberResult.Error!); 
        }
    }
}
