using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.InviteCodes.Commands.CreateInviteCode;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;
using PiggyApp.Threads.Application.InviteCodes.Queries.GetActiveInviteCodeByThreadId;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/{threadId}/invite-codes")]
    [Authorize]
    public class InviteCodeController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<InviteCodeResponseDto>> Get([FromRoute] Guid threadId, CancellationToken ct = default) 
        {
            var getCodeResult = await mediator.Send(new GetActiveInviteCodeByThreadIdQuery(threadId), ct);
            if (getCodeResult.IsFailure)
            {
                return this.ToProblem<InviteCodeResponseDto>(getCodeResult.Error!);
            }
            return Ok(getCodeResult.Data);
        }  

        [HttpPost]
        public async Task<IActionResult> Create([FromRoute] Guid threadId, CancellationToken ct = default)
        {
            var createCodeResult = await mediator.Send(new CreateInviteCodeCommand(threadId), ct);
            if (createCodeResult.IsFailure) 
            {
                return this.ToProblem(createCodeResult.Error!);
            }
            return CreatedAtAction(nameof(Get), new { threadId }, createCodeResult.Data);
        }
    }
}
