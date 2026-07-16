using FluentValidation;
using PiggyApp.Threads.Domain.Constants;

namespace PiggyApp.Threads.Application.InviteCodes.CreateInviteCode
{
    public sealed class CreateInviteCodeCommandValidator : AbstractValidator<CreateInviteCodeCommand>
    {
        public CreateInviteCodeCommandValidator()
        {
            RuleFor(command => command.ThreadType)
                .IsInEnum();

            When(command => command.ThreadType == ThreadTypeFilter.Group, () =>
            {
                RuleFor(command => command.ThreadId)
                    .NotNull()
                    .NotEmpty()
                    .WithMessage("Thread ID is required for a group invite code.");
            });

            When(command => command.ThreadType == ThreadTypeFilter.Contact, () =>
            {
                RuleFor(command => command.ThreadId)
                    .Null()
                    .WithMessage("Thread ID must not be provided for a contact invite code.");

                RuleFor(command => command.CurrencyCode)
                    .NotEmpty()
                    .Matches("^[A-Z]{3}$")
                    .WithMessage("Currency must be a valid ISO 4217 currency code, e.g. PLN, EUR, USD.");
            });
        }
    }
}
