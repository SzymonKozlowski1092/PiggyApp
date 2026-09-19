using FluentValidation;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.Threads.Commands.Group.CreateGroup
{
    public sealed class CreateGroupCommandValidator : AbstractValidator<CreateGroupCommand>
    {
        public CreateGroupCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Group Name is required.")
                .MaximumLength(GroupThreadName.MaxLength).WithMessage($"Group Name must not exceed {GroupThreadName.MaxLength} characters.");

            RuleFor(x => x.CurrencyCode)
                    .NotEmpty()
                    .Matches("^[A-Z]{3}$")
                    .WithMessage("Currency must be a valid ISO 4217 currency code, e.g. PLN, EUR, USD.");
        }
    }
}
