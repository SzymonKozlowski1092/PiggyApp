using System.Net.Mail;
using FluentValidation;
using MediatR;
using PiggyApp.Shared.Utils.Application.Results;

namespace PiggyApp.Identity.Application.Users.Commands.ChangeEmail;

public sealed record SendChangeEmailCommand(string NewEmail) : IRequest<ApplicationResult>;

public sealed class SendChangeEmailCommandValidator : AbstractValidator<SendChangeEmailCommand>
{
    public SendChangeEmailCommandValidator()
    {
        RuleFor(x => x.NewEmail)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .EmailAddress()
            .Must(email =>
            {
                var address = email.Trim();
                return address.Length <= 254 && MailAddress.TryCreate(address, out var mailbox) && mailbox.Address == address;
            })
            .WithMessage("Enter a valid new email address.");
    }
}
