using MediatR;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Shared.Utils.Api.Extensions;
using PiggyApp.Identity.Application.Users.Dtos;
using PiggyApp.Identity.Application.Users.Queries.GetUserById;
using Microsoft.AspNetCore.Authorization;
using PiggyApp.Identity.Application.Users.Commands.ChangeEmail;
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

        [HttpPost("change-email/send")]
        public async Task<IActionResult> SendChangeEmail(
            [FromBody] SendChangeEmailCommand request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            return result.IsSuccess ? NoContent() : this.ToProblem(result.Error!);
        }

        [HttpPost("change-email/confirm")]
        public async Task<IActionResult> ConfirmChangeEmail(
            [FromBody] ConfirmChangeEmailCommand request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            return result.IsSuccess ? NoContent() : this.ToProblem(result.Error!);
        }
    }
}
