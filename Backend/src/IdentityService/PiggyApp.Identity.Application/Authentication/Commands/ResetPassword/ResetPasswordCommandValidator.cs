using FluentValidation;

namespace PiggyApp.Identity.Application.Authentication.Commands.ResetPassword;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Code).NotEmpty().Matches(@"\A[0-9]{6}\z")
            .WithMessage("Enter a six-digit reset code.");
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage("New password is required.");
        RuleFor(x => x.RepeatNewPassword).Equal(x => x.NewPassword).WithMessage("Passwords must match.");
    }
}
