using FluentValidation;

namespace PiggyApp.UserProfile.Application.Profiles.Commands.ChangeUsername
{
    public sealed class ChangeUsernameCommandValidator : AbstractValidator<ChangeUsernameCommand>
    {
        public ChangeUsernameCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required")
                .MinimumLength(2).WithMessage("Username must be at least 2 characters long")
                .MaximumLength(50).WithMessage("Username must not exceed 50 characters");
        }
    }
}
