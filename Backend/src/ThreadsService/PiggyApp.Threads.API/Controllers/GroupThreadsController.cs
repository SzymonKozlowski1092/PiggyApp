using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Backend.Shared.Application.Common;
using PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup;
using PiggyApp.Threads.Application.Threads.Groups.Commands.JoinGroupThreadByInviteCode;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;
using PiggyApp.Threads.Application.Threads.Groups.Queries.GetGroupById;
using PiggyApp.Threads.Application.Threads.Groups.Queries.GetPagedMyGroups;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/groups")]
    [Authorize]
    public sealed class GroupThreadsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{threadId}")]
        public async Task<ActionResult<GroupThreadResponseDto>> GetById([FromRoute] Guid threadId, CancellationToken ct)
        {
            var getGroupResult = await mediator.Send(new GetGroupByIdQuery(threadId), ct);
            if (getGroupResult.IsFailure)
            {
                return this.ToProblem<GroupThreadResponseDto>(getGroupResult.Error!);
            }
            return Ok(getGroupResult.Data);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<GroupThreadPreviewResponseDto>>> GetPagedMyGroups(
            [FromQuery] GetPagedMyGroupsQuery query,
            CancellationToken ct)
        {
            var getGroupsResult = await mediator.Send(query, ct);
            if (getGroupsResult.IsFailure)
            {
                return this.ToProblem<PagedResult<GroupThreadPreviewResponseDto>>(getGroupsResult.Error!);
            }
            return Ok(getGroupsResult.Data);
        }

        [HttpPost]
        public async Task<ActionResult<GroupThreadPreviewResponseDto>> Create(
            [FromBody] CreateGroupCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<GroupThreadPreviewResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }

        [HttpPost("join")]
        public async Task<IActionResult> Join(
            [FromBody] JoinGroupThreadByInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem(result.Error!);
            }

            return NoContent();
        }
    }
}
