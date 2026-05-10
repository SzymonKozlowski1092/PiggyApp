using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.Logout
{
    internal class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(x => x.DeviceId)
                .NotEmpty().WithMessage("DeviceId field is required");
        }
    }
}
