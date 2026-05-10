using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.RefreshSessionCommand
{
    internal sealed class RefreshSessionCommandValidator : AbstractValidator<RefreshSessionCommand>
    {
        public RefreshSessionCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is required.");
        }
    }
}
