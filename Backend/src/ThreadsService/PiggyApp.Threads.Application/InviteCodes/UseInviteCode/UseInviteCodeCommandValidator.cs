using FluentValidation;
using PiggyApp.Threads.Domain.ValueObjects;

namespace PiggyApp.Threads.Application.InviteCodes.UseInviteCode
{
    public sealed class UseInviteCodeCommandValidator : AbstractValidator<UseInviteCodeCommand>
    {
        public UseInviteCodeCommandValidator()
        {
            RuleFor(command => command.InviteCode)
                .NotEmpty()
                .Length(InviteCodeValue.Length)
                .WithMessage($"Invite code must contain exactly {InviteCodeValue.Length} characters.");
        }
    }
}
