using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.SendEmailVerification
{
    internal class SendEmailVerificationCommandValidator : AbstractValidator<SendEmailVerificationCommand>
    {
        public SendEmailVerificationCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.");
        }
    }
}
