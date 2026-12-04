using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Account;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Account;

namespace PiggyApp.Frontend.Application.Auth.Commands.ChangePassword;

internal sealed class ChangePasswordCommandHandler(
    IAccountApiClient accountApiClient,
    ISecureStorageService secureStorage) : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var result = await accountApiClient.ChangePasswordAsync(
            new ChangePasswordRequestDto(request.OldPassword, request.NewPassword, request.RepeatNewPassword), ct);
        if (!result.IsSuccess)
        {
            var message = result.ErrorResponse?.Status switch
            {
                400 => "Podaj obecne hasło i upewnij się, że nowe hasło i jego powtórzenie są takie same.",
                403 => "Obecne hasło jest nieprawidłowe.",
                409 => "Hasło zostało już zmienione. Spróbuj ponownie z aktualnym hasłem.",
                _ => "Nie udało się zmienić hasła. Spróbuj ponownie."
            };
            return Result.Failure(result.ToAppError(message, includeServerDetails: false));
        }

        await secureStorage.ClearAuthSessionAsync();
        return Result.Success();
    }
}
