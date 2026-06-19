using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.InviteCodes.Commands.CreateGroupInviteCode;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;
using PiggyApp.Threads.Application.InviteCodes.Queries.GetActiveGroupInviteCode;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/groups/{groupThreadId:guid}/invite-codes")]
    [Authorize]
    public sealed class GroupInviteCodesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<InviteCodeResponseDto>> Get([FromRoute] Guid groupThreadId, CancellationToken ct = default)
        {
            var getCodeResult = await mediator.Send(new GetActiveGroupInviteCodeQuery(groupThreadId), ct);
            if (getCodeResult.IsFailure)
            {
                return this.ToProblem<InviteCodeResponseDto>(getCodeResult.Error!);
            }

            return Ok(getCodeResult.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromRoute] Guid groupThreadId, CancellationToken ct = default)
        {
            var createCodeResult = await mediator.Send(new CreateGroupInviteCodeCommand(groupThreadId), ct);
            if (createCodeResult.IsFailure)
            {
                return this.ToProblem(createCodeResult.Error!);
            }

            return CreatedAtAction(nameof(Get), new { groupThreadId }, createCodeResult.Data);
        }
    }
}
