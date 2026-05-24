using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Backend.Shared.API.Extensions;
using PiggyApp.UserProfile.Application.UserPreferences.Commands;
using PiggyApp.UserProfile.Application.UserPreferences.Dtos;
using PiggyApp.UserProfile.Application.UserPreferences.Queries.GetUserPreferencesById;

namespace PiggyApp.UserProfile.API.Controllers
{
    [ApiController]
    [Route("api/user-preferences")]
    public class UserPreferencesController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{userId:guid}")]
        public async Task<ActionResult<UserPreferencesResponseDto>> GetById([FromRoute] Guid userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetUserPreferencesByIdQuery(userId), cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<UserPreferencesResponseDto>(result.Error!);
            }

            return Ok(result.Data!);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserPreferencesCommand request, CancellationToken cancellationToken = default)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem(result.Error!);
            }

            return CreatedAtAction(nameof(GetById), new { userId = result.Data!.UserId }, result.Data);
        }
    }
}
