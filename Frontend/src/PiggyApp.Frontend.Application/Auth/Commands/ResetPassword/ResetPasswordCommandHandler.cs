using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Auth.Requests;

namespace PiggyApp.Frontend.Application.Auth.Commands.ResetPassword;

internal sealed class ResetPasswordCommandHandler(IAuthApiClient authApiClient)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var result = await authApiClient.ResetPasswordAsync(
            new ResetPasswordRequest(request.Email, request.Code, request.NewPassword, request.RepeatNewPassword), ct);
        if (result.IsSuccess) return Result.Success();

        var message = result.ErrorResponse?.Status switch
        {
            400 when result.ErrorResponse.Errors?.Count > 0 => "Sprawdź adres e-mail, sześciocyfrowy kod i powtórzenie hasła.",
            400 => "Kod resetu hasła jest nieprawidłowy lub wygasł. Sprawdź kod lub poproś o nowy.",
            _ => "Nie udało się zresetować hasła. Spróbuj ponownie."
        };
        return Result.Failure(result.ToAppError(message, includeServerDetails: false));
    }
}
