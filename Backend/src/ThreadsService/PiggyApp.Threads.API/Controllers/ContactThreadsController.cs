using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.Threads.API.Models.Contacts;
using PiggyApp.Threads.Application.Threads.Contacts.Commands.ChangeContactName;
using PiggyApp.Threads.Application.Threads.Contacts.Commands.JoinContactThreadByInviteCode;
using PiggyApp.Threads.Application.Threads.Contacts.Dtos.Responses;
using PiggyApp.Threads.Application.Threads.Contacts.Queries.GetContactThreadById;

namespace PiggyApp.Threads.API.Controllers
{
    [ApiController]
    [Route("api/threads/contacts")]
    [Authorize]
    public sealed class ContactThreadsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{contactThreadId:guid}")]
        public async Task<ActionResult<ContactThreadResponseDto>> GetById(
            [FromRoute] Guid contactThreadId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetContactThreadByIdQuery(contactThreadId), cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<ContactThreadResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }

        [HttpPost("join")]
        public async Task<IActionResult> Join(
            [FromBody] JoinContactThreadByInviteCodeCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem(result.Error!);
            }

            return NoContent();
        }

        [HttpPut("{contactThreadId:guid}/name")]
        public async Task<IActionResult> ChangeName(
            [FromRoute] Guid contactThreadId,
            [FromBody] ChangeContactNameRequest request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new ChangeContactNameCommand(contactThreadId, request.Name),
                cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem(result.Error!);
            }

            return NoContent();
        }
    }
}
