using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Application.InviteCodes.GetActiveThreadInviteCode;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Application.Threads.Queries.GetPagedUserThreads;
using PiggyApp.Threads.Application.Threads.Queries.GetThreadById;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads")]
    [Authorize]
    public sealed class ThreadsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<ThreadPreviewResponseDto>>> GetPagedUserThreads(
            [FromQuery] GetPagedUserThreadsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<PagedResult<ThreadPreviewResponseDto>>(result.Error!);
            }

            return Ok(result.Data);
        }

        [HttpGet("{threadId:guid}")]
        public async Task<ActionResult<ThreadDetailsResponseDto>> GetThreadById(
            [FromRoute] Guid threadId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetThreadByIdQuery(threadId),
                cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<ThreadDetailsResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }

        [HttpGet("{threadId:guid}/invite-codes")]
        public async Task<ActionResult<InviteCodeResponseDto>> GetActiveInviteCode(
            [FromRoute] Guid threadId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetActiveThreadInviteCodeQuery(threadId),
                cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<InviteCodeResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }
    }
}
