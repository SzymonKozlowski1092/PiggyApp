using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Auth;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.Auth.Requests;

namespace PiggyApp.Frontend.Application.Auth.Commands.SendPasswordReset;

internal sealed class SendPasswordResetCommandHandler(IAuthApiClient authApiClient)
    : IRequestHandler<SendPasswordResetCommand, Result>
{
    public async Task<Result> Handle(SendPasswordResetCommand request, CancellationToken ct)
    {
        var result = await authApiClient.SendPasswordResetAsync(new SendPasswordResetRequest(request.Email), ct);
        if (result.IsSuccess) return Result.Success();

        var message = result.ErrorResponse?.Status == 400
            ? "Sprawdź, czy podany adres e-mail jest prawidłowy."
            : "Nie udało się wysłać prośby o reset hasła. Spróbuj ponownie.";
        return Result.Failure(result.ToAppError(message, includeServerDetails: false));
    }
}
