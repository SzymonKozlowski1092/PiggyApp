using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.InviteCodes.CreateInviteCode;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Application.InviteCodes.UseInviteCode;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/invite-codes")]
    [Authorize]
    public sealed class InviteCodeController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<InviteCodeResponseDto>> Create(
            [FromBody] CreateInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<InviteCodeResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }

        [HttpPost("{inviteCode}/use")]
        public async Task<IActionResult> Use(
            [FromRoute] string inviteCode,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new UseInviteCodeCommand(inviteCode),
                cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem(result.Error!);
            }

            return NoContent();
        }
    }
}
