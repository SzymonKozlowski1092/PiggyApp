using FluentValidation;

namespace PiggyApp.Threads.Application.Threads.Groups.Commands.CreateGroup
{
    public sealed class CreateGroupCommandValidator : AbstractValidator<CreateGroupCommand>
    {
        public CreateGroupCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.CurrencyCode)
                .NotEmpty()
                .Matches("^[A-Z]{3}$")
                .WithMessage("Currency must be a valid ISO 4217 currency code, e.g. PLN, EUR, USD.");

            RuleFor(x => x.AvatarUrl)
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out var parsedUri) &&
                             (parsedUri.Scheme == Uri.UriSchemeHttp || parsedUri.Scheme == Uri.UriSchemeHttps))
                .When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl))
                .WithMessage("AvatarUrl must be an absolute HTTP or HTTPS URL.");
        }
    }
}
