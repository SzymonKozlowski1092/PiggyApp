using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.API.Extensions;
using PiggyApp.Application.Authentication.Commands.ConfirmEmail;
using PiggyApp.Application.Authentication.Commands.Login;
using PiggyApp.Application.Authentication.Commands.Logout;
using PiggyApp.Application.Authentication.Commands.LogoutAllDevices;
using PiggyApp.Application.Authentication.Commands.RefreshSessionCommand;
using PiggyApp.Application.Authentication.Commands.RegisterUser;
using PiggyApp.Application.Authentication.Commands.SendEmailVerification;
using PiggyApp.Application.Authentication.Dtos;

namespace PiggyApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<Guid>> Register([FromBody] RegisterUserCommand registerUser)
        {
            var commandResult = await mediator.Send(registerUser);

            if (commandResult.IsFailure)
                return this.TCommandResultErrorToResponse(commandResult);

            return CreatedAtRoute(
                "GetUserById",
                new { userId = commandResult.Data },
                new { Message = "Account has been successfully created! Confirm it by entering the code sent to your email address." });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginCommand loginCommand)
        {
            var commandResult = await mediator.Send(loginCommand);

            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.TCommandResultErrorToResponse(commandResult);
        }

        [HttpPost("refresh-session")]
        public async Task<ActionResult<AuthResponseDto>> RefreshSession(
            [FromBody] RefreshSessionCommand refreshSessionCommand)
        {
            var commandResult = await mediator.Send(refreshSessionCommand);

            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.TCommandResultErrorToResponse(commandResult);
        }

        [HttpPost("email-verification/send")]
        public async Task<ActionResult<SendEmailVerificationResponseDto>> SendEmailVerification(
            [FromBody] SendEmailVerificationCommand sendEmailVerificationCommand)
        {
            var commandResult = await mediator.Send(sendEmailVerificationCommand);

            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.TCommandResultErrorToResponse(commandResult);
        }

        [HttpPost("email-verification/confirm")]
        public async Task<ActionResult<ConfirmEmailResponseDto>> ConfirmEmail([FromBody] ConfirmEmailCommand confirmEmailCommand)
        {
            var commandResult = await mediator.Send(confirmEmailCommand);
            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.TCommandResultErrorToResponse(commandResult);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody]LogoutCommand loginCommand)
        {
            var commandResult = await mediator.Send(loginCommand);
            return commandResult.IsSuccess ?
                NoContent() :
                this.CommandResultErrorToResponse(commandResult);
        }

        [HttpPost("logout-all-devices")]
        [Authorize]
        public async Task<IActionResult> LogoutAllDevices()
        {
            var commandResult = await mediator.Send(new LogoutAllDevicesCommand());
            return commandResult.IsSuccess ?
                NoContent() :
                this.CommandResultErrorToResponse(commandResult);
        }
    }
}
