using MediatR;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.Auth.Commands.ChangeEmail;

internal sealed class SendChangeEmailCommandHandler(IAccountApiClient accountApiClient)
    : IRequestHandler<SendChangeEmailCommand, Result>
{
    public async Task<Result> Handle(SendChangeEmailCommand request, CancellationToken ct)
    {
        var result = await accountApiClient.SendChangeEmailAsync(new SendChangeEmailRequestDto(request.NewEmail), ct);
        if (result.IsSuccess) return Result.Success();

        var message = result.ErrorResponse?.Status switch
        {
            400 => "Podaj prawidłowy adres e-mail, inny niż obecny.",
            409 => "Ten adres e-mail jest już używany.",
            _ => "Nie udało się wysłać kodu. Spróbuj ponownie."
        };
        return Result.Failure(result.ToAppError(message, includeServerDetails: false));
    }
}
