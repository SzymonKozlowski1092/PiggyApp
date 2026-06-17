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

            RuleFor(x => x.ThreadTypeId)
                .NotEmpty()
                .GreaterThanOrEqualTo(1)
                .WithMessage("ThreadTypeId must be greater than or equal to 1.");
        }
    }
}
