using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Shared.Utils.Api.Extensions;
using PiggyApp.UserProfile.Application.Profiles.Commands.ChangeUsername;
using PiggyApp.UserProfile.Application.Profiles.Commands.CreateProfile;
using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;
using PiggyApp.UserProfile.Application.Profiles.Queries.GetProfileById;

namespace PiggyApp.UserProfile.API.Controllers
{
    [ApiController]
    [Route("api/profiles")]
    public class ProfileController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{userId:guid}")]
        public async Task<ActionResult<ProfileResponseDto>> GetProfileById([FromRoute] Guid userId, CancellationToken ct)
        {
            var result = await mediator.Send(new GetProfileByIdQuery(userId), ct);
            if (result.IsFailure)
            {
                return this.ToProblem<ProfileResponseDto>(result.Error!);
            }
            
            return Ok(result.Data!);
        }

        [HttpPost]
        public async Task<ActionResult<ProfileResponseDto>> Create(CreateProfileCommand request, CancellationToken ct)
        {
            var result = await mediator.Send(request, ct);
            if (result.IsFailure)
            {
                return this.ToProblem<ProfileResponseDto>(result.Error!);
            }
            
            return CreatedAtAction(nameof(GetProfileById), new { userId = result.Data!.UserId }, result.Data);
        }

        [Authorize]
        [HttpPut("username")]
        public async Task<ActionResult<ProfileResponseDto>> ChangeUsername(
            [FromBody] ChangeUsernameCommand request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            if (result.IsFailure)
            {
                return this.ToProblem<ProfileResponseDto>(result.Error!);
            }

            return Ok(result.Data);
        }
    }
}
