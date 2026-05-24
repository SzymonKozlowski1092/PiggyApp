using FluentValidation;

namespace PiggyApp.UserProfile.Application.UserPreferences.Commands
{
    internal sealed class CreateUserPreferencesCommandValidator : AbstractValidator<CreateUserPreferencesCommand>
    {
        public CreateUserPreferencesCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");
            RuleFor(x => x.CurrencyCode)
                .NotEmpty().WithMessage("CurrencyCode is required");
            RuleFor(x => x.LanguageCode)
                .NotEmpty().WithMessage("LanguageCode is required");
        }
    }
}
