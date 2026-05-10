using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.ConfirmEmail
{
    internal class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Verification code is required");
        }
    }
}
