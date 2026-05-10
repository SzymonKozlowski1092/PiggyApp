using FluentValidation;
using PiggyApp.Identity.Application.Abstractions;

namespace PiggyApp.Identity.Application.Authentication.Commands.RegisterUser
{
    public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator(IDateTimeProvider dateTimeProvider)
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.");
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.");
            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .LessThan(DateOnly.FromDateTime(dateTimeProvider.UtcNow.UtcDateTime))
                .WithMessage("Date of birth must be in the past.");

            RuleFor(x => x.CurrencyId)
                .NotNull().WithMessage("CurrencyId is required");
            RuleFor(x => x.LanguageId)
                .NotNull().WithMessage("LanguageId is required");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required.");

        }
    }
}
