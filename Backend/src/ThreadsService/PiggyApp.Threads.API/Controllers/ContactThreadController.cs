using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Application.InviteCodes.GetActiveContactInviteCode;
using PiggyApp.Threads.Application.Threads.Commands.Contact.CreatePlaceholderContact;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/contacts")]
    public class ContactThreadController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreatePlaceholderContact(
            [FromBody] CreatePlaceholderContactCommand request,
            CancellationToken cancellationToken)
        {
            var createResult = await mediator.Send(request, cancellationToken);
            return createResult.IsSuccess
                ? Ok(createResult.Data)
                : this.ToProblem(createResult.Error!);
        }

        [Authorize]
        [HttpGet("invite-codes")]
        public async Task<ActionResult<InviteCodeResponseDto>> GetActiveInviteCode(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetActiveContactInviteCodeQuery(),
                cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<InviteCodeResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }
    }
}
