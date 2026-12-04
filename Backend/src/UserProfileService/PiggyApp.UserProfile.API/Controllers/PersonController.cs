using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Shared.Utils.Api.Extensions;
using PiggyApp.UserProfile.Application.Persons.Commands.ChangePerson;
using PiggyApp.UserProfile.Application.Persons.Commands.CreatePerson;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Application.Persons.Queries.GetPersonById;

namespace PiggyApp.UserProfile.API.Controllers
{
    [ApiController]
    [Route("api/persons")]
    public class PersonController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{userId:guid}")]
        public async Task<ActionResult<PersonResponseDto>> GetPersonById([FromRoute] Guid userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetPersonByIdQuery(userId), cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<PersonResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult<PersonResponseDto>> CreatePerson(
            [FromBody] CreatePersonCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<PersonResponseDto>(result.Error!);
            }

            return CreatedAtAction(nameof(GetPersonById), new { userId = result.Data!.UserId }, result.Data);
        }

        [Authorize]
        [HttpPatch("change")]
        public async Task<ActionResult<PersonResponseDto>> ChangePerson(
            [FromBody] ChangePersonCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<PersonResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }
    }
}
