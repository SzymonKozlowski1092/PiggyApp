using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.Login
{
    internal class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Email is required");
            RuleFor(x => x.DeviceId)
                .NotEmpty().WithMessage("DeviceId is required");
        }
    }
}
