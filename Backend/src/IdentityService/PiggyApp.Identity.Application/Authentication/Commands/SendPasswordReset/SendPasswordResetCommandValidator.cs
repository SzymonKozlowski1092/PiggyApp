using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendPasswordReset;

public sealed class SendPasswordResetCommandValidator : AbstractValidator<SendPasswordResetCommand>
{
    public SendPasswordResetCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
