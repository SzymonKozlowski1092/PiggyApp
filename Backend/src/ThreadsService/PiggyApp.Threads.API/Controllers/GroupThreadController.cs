using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.Threads.Commands.Group.CreateGroup;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/groups")]
    public class GroupThreadController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateGroupCommand request, CancellationToken ct)
        {
            var createResult = await mediator.Send(request, ct);
            return createResult.IsSuccess
                ? Ok(createResult.Data)
                : this.ToProblem(createResult.Error!);
        }
    }
}
