using FluentValidation;
using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Users.Commands.ChangeEmail;

public sealed record ConfirmChangeEmailCommand(string Code) : IRequest<ApplicationResult>;

public sealed class ConfirmChangeEmailCommandValidator : AbstractValidator<ConfirmChangeEmailCommand>
{
    public ConfirmChangeEmailCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().Matches(@"\A[0-9]{6}\z")
            .WithMessage("Enter a six-digit email change code.");
    }
}
