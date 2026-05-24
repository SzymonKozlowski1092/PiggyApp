using FluentValidation;

namespace PiggyApp.UserProfile.Application.Profiles.Commands.CreateProfile
{
    internal sealed class CreateProfileValidator : AbstractValidator<CreateProfileCommand>
    {
        public CreateProfileValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");
            
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required")
                .MinimumLength(2).WithMessage("Username must be at least 2 characters long")
                .MaximumLength(50).WithMessage("Username must not exceed 50 characters");
             
            RuleFor(x => x.AvatarUrl)
                .MaximumLength(300).WithMessage("AvatarUrl must not exceed 300 characters");
        }
    }
}
