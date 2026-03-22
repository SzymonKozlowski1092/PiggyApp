using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PiggyApp.API.Extensions;
using PiggyApp.Application.Authentication.Commands.ConfirmEmail;
using PiggyApp.Application.Authentication.Commands.RegisterUser;
using PiggyApp.Application.Authentication.Commands.SendEmailVerification;
using PiggyApp.Application.Authentication.Dtos;

namespace PiggyApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Authorize]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        [AllowAnonymous]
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

        [HttpPost("send/email-verification-code")]
        [AllowAnonymous]
        public async Task<ActionResult<SendEmailVerificationResultDto>> SendEmailVerification(
            [FromBody] SendEmailVerificationCommand sendEmailVerificationCommand)
        {
            var commandResult = await mediator.Send(sendEmailVerificationCommand);

            if (commandResult.IsFailure)
                return this.TCommandResultErrorToResponse(commandResult);

            return Ok(commandResult.Data);
        }

        [HttpPost("confirm-email")]
        [AllowAnonymous]
        public async Task<ActionResult<ConfirmEmailDto>> ConfirmEmail([FromBody] ConfirmEmailCommand confirmEmailCommand)
        {
            var commandResult = await mediator.Send(confirmEmailCommand);
            return commandResult.IsSuccess ?
                Ok(commandResult.Data) :
                this.TCommandResultErrorToResponse(commandResult);
        }
    }
}
