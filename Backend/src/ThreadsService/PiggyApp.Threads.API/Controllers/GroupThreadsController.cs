using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup;
using PiggyApp.Threads.Application.Threads.Groups.Commands.JoinGroupThreadByInviteCode;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/groups")]
    [Authorize]
    public sealed class GroupThreadsController(IMediator mediator) : ControllerBase
    {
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
