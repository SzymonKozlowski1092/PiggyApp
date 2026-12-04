using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.Shared.Utils.Api.Extensions;
using PiggyApp.Identity.Application.Authentication.Commands.ConfirmEmail;
using PiggyApp.Identity.Application.Authentication.Commands.Login;
using PiggyApp.Identity.Application.Authentication.Commands.Logout;
using PiggyApp.Identity.Application.Authentication.Commands.LogoutAllDevices;
using PiggyApp.Identity.Application.Authentication.Commands.RefreshSessionCommand;
using PiggyApp.Identity.Application.Authentication.Commands.RegisterUser;
using PiggyApp.Identity.Application.Authentication.Commands.ResetPassword;
using PiggyApp.Identity.Application.Authentication.Commands.SendEmailVerification;
using PiggyApp.Identity.Application.Authentication.Commands.SendPasswordReset;
using PiggyApp.Identity.Application.Authentication.Dtos;

namespace PiggyApp.Identity.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand registerUser)
        {
            var commandResult = await mediator.Send(registerUser);

            if (commandResult.IsFailure)
                return this.ToProblem(commandResult.Error!);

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
                this.ToProblem<AuthResponseDto>(commandResult.Error!);
        }

        [HttpPost("refresh-session")]
        public async Task<ActionResult<AuthResponseDto>> RefreshSession(
            [FromBody] RefreshSessionCommand refreshSessionCommand)
        {
            var commandResult = await mediator.Send(refreshSessionCommand);

            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.ToProblem<AuthResponseDto>(commandResult.Error!);
        }

        [HttpPost("email-verification/send")]
        public async Task<ActionResult<SendEmailVerificationResponseDto>> SendEmailVerification(
            [FromBody] SendEmailVerificationCommand sendEmailVerificationCommand)
        {
            var commandResult = await mediator.Send(sendEmailVerificationCommand);

            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.ToProblem<SendEmailVerificationResponseDto>(commandResult.Error!);
        }

        [HttpPost("email-verification/confirm")]
        public async Task<ActionResult<ConfirmEmailResponseDto>> ConfirmEmail([FromBody] ConfirmEmailCommand confirmEmailCommand)
        {
            var commandResult = await mediator.Send(confirmEmailCommand);
            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.ToProblem<ConfirmEmailResponseDto>(commandResult.Error!);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody]LogoutCommand loginCommand)
        {
            var commandResult = await mediator.Send(loginCommand);
            return commandResult.IsSuccess ?
                NoContent() :
                this.ToProblem(commandResult.Error!);
        }

        [HttpPost("logout-all-devices")]
        [Authorize]
        public async Task<IActionResult> LogoutAllDevices()
        {
            var commandResult = await mediator.Send(new LogoutAllDevicesCommand());
            return commandResult.IsSuccess ?
                NoContent() :
                this.ToProblem(commandResult.Error!);
        }

        [HttpPost("reset-password/send")]
        [AllowAnonymous]
        public async Task<IActionResult> SendResetPassword(
            [FromBody] SendPasswordResetCommand request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            return result.IsSuccess ? NoContent() : this.ToProblem(result.Error!);
        }

        [HttpPost("reset-password/confirm")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmResetPassword(
            [FromBody] ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(request, cancellationToken);
            return result.IsSuccess ? NoContent() : this.ToProblem(result.Error!);
        }
    }
}
