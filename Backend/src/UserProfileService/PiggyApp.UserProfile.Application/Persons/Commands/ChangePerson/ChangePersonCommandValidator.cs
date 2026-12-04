using FluentValidation;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;

namespace PiggyApp.UserProfile.Application.Persons.Commands.ChangePerson
{
    public sealed class ChangePersonCommandValidator : AbstractValidator<ChangePersonCommand>
    {
        public ChangePersonCommandValidator(IDateTimeProvider dateTimeProvider)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("FirstName is required")
                .MaximumLength(50).WithMessage("FirstName must not exceed 50 characters")
                .When(x => x.FirstName is not null);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("LastName is required")
                .MaximumLength(50).WithMessage("LastName must not exceed 50 characters")
                .When(x => x.LastName is not null);

            RuleFor(x => x.DateOfBirth)
                .Must(date => date != DateOnly.MinValue).WithMessage("DateOfBirth is required")
                .Must(date => date < DateOnly.FromDateTime(dateTimeProvider.UtcNow.DateTime))
                .WithMessage("DateOfBirth must be in the past")
                .When(x => x.DateOfBirth.HasValue);
        }
    }
}
