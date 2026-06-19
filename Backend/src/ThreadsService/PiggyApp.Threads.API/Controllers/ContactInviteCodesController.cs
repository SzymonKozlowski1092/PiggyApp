using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.InviteCodes.Commands.CreateContactInviteCode;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/contacts/invite-codes")]
    [Authorize]
    public sealed class ContactInviteCodesController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<InviteCodeResponseDto>> Create(
            [FromBody] CreateContactInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<InviteCodeResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }
    }
}
