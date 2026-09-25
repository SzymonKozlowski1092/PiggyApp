using FluentValidation;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.Threads.Commands.Contact.CreatePlaceholderContact
{
    public sealed class CreatePlaceholderContactCommandValidator : AbstractValidator<CreatePlaceholderContactCommand>
    {
        public CreatePlaceholderContactCommandValidator()
        {
            RuleFor(x => x.contactDisplayName)
                .NotEmpty().WithMessage("Contact display name is required.")
                .MaximumLength(ThreadMemberDisplayName.MaxLength).WithMessage(
                    $"Contact display name must not exceed {ThreadMemberDisplayName.MaxLength} characters.");

            RuleFor(x => x.currencyCode)
                .NotEmpty().WithMessage("Currency code is required.");
        }
    }
}
