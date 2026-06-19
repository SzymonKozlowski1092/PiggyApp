using FluentValidation;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.Threads.Contacts.Commands.ChangeContactName
{
    public sealed class ChangeContactNameCommandValidator : AbstractValidator<ChangeContactNameCommand>
    {
        public ChangeContactNameCommandValidator()
        {
            RuleFor(command => command.ContactThreadId)
                .NotEmpty()
                .WithMessage("ContactThreadId is required.");

            RuleFor(command => command.Name)
                .NotEmpty()
                .MaximumLength(ContactName.MaxLength)
                .Must(name => !name!.Any(char.IsControl))
                .When(command => command.Name is not null)
                .WithMessage("Name must contain between 1 and 100 valid characters.");
        }
    }
}
