using FluentValidation;

namespace PiggyApp.Identity.Application.Users.Commands.ChangePassword
{
    public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.oldPassword)
                .NotEmpty()
                .WithMessage("Current password is required.");

            RuleFor(x => x.newPassword)
                .NotEmpty()
                .WithMessage("New password is required.");

            RuleFor(x => x.repeatNewPassword)
                .Equal(x => x.newPassword)
                .WithMessage("Passwords must match.");
        }
    }
}
