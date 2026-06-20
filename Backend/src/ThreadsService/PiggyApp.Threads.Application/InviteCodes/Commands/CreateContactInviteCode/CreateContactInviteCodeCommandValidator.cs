using FluentValidation;

namespace PiggyApp.Threads.Application.InviteCodes.Commands.CreateContactInviteCode
{
    public sealed class CreateContactInviteCodeCommandValidator : AbstractValidator<CreateContactInviteCodeCommand>
    {
        public CreateContactInviteCodeCommandValidator()
        {
            RuleFor(command => command.CurrencyCode)
                .NotEmpty()
                .Matches("^[A-Z]{3}$")
                .WithMessage("Currency must be a valid ISO 4217 currency code, e.g. PLN, EUR, USD.");
        }
    }
}
