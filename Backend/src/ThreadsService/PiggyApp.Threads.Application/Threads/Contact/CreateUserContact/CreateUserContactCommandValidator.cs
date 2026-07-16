using FluentValidation;
using PiggyApp.Threads.Application.Threads.Contact.CreateContact;

namespace PiggyApp.Threads.Application.Threads.Contact.CreateUserContact
{
    public sealed class CreateUserContactCommandValidator : AbstractValidator<CreateUserContactCommand>
    {
        public CreateUserContactCommandValidator()
        {
            RuleFor(x => x.ContactProfileId)
                .NotEmpty().WithMessage("Contact profile ID must not be empty.")
                .Must(id => id != Guid.Empty).WithMessage("Contact profile ID must not be an empty GUID.");
            
            RuleFor(x => x.CurrencyCode)
                .NotEmpty().WithMessage("Currency code must not be empty.");

        }
    }
}
