using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.Threads.Dtos.Responses;
using PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup;
using PiggyApp.Threads.Application.Threads.Groups.Commands.JoinThreadByInviteCode;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads")]
    [Authorize]
    public class ThreadsController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ThreadPreviewResponseDto>> Create([FromBody] CreateGroupCommand request)
        {
            var createGroupResult = await mediator.Send(request);
            if (createGroupResult.IsFailure) 
            {
                return this.ToProblem<ThreadPreviewResponseDto>(createGroupResult.Error!);
            }
            return Ok(createGroupResult.Data);
        }

        [HttpPost("join")]
        public async Task<IActionResult> Join([FromBody] JoinThreadByInviteCodeCommand request, CancellationToken ct = default)
        {
            var joinResult = await mediator.Send(request, ct);
            if (joinResult.IsFailure)
            {
                return this.ToProblem(joinResult.Error!);
            }
            return NoContent();
        }
    }
}
