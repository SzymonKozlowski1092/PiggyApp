using MediatR;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.Auth.Commands.ChangeEmail;

internal sealed class ConfirmChangeEmailCommandHandler(IAccountApiClient accountApiClient)
    : IRequestHandler<ConfirmChangeEmailCommand, Result>
{
    public async Task<Result> Handle(ConfirmChangeEmailCommand request, CancellationToken ct)
    {
        var result = await accountApiClient.ConfirmChangeEmailAsync(new ConfirmChangeEmailRequestDto(request.Code), ct);
        if (result.IsSuccess) return Result.Success();

        var message = result.ErrorResponse?.Status switch
        {
            400 => "Kod zmiany adresu e-mail jest nieprawidłowy lub wygasł. Sprawdź kod lub poproś o nowy.",
            409 => "Ten adres e-mail jest już używany. Wybierz inny adres.",
            _ => "Nie udało się zmienić adresu e-mail. Spróbuj ponownie."
        };
        return Result.Failure(result.ToAppError(message, includeServerDetails: false));
    }
}
