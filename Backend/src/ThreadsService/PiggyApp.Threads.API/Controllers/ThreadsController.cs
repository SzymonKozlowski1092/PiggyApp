using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.Threads.Dtos.Responses;
using PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("/api/threads")]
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
    }
}
