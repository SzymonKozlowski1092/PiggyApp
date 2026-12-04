using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Shared.Utils.Api.Extensions;
using PiggyApp.Identity.Application.Users.Dtos;
using PiggyApp.Identity.Application.Users.Queries.GetUserById;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Identity.Application.Users.Commands.ChangePassword;

namespace PiggyApp.Identity.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{userId}", Name = "GetUserById")]
        public async Task<ActionResult<UserDto>> GetUserById([FromRoute] Guid userId) 
        {
            var commandResult = await mediator.Send(new GetUserByIdQuery(userId));
            return commandResult.IsSuccess ? 
                Ok(commandResult.Data) : 
                this.ToProblem<UserDto>(commandResult.Error!);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var commandResult = await mediator.Send(request, cancellationToken);
            return commandResult.IsSuccess ?
                NoContent() :
                this.ToProblem(commandResult.Error!);
        }
    }
}
