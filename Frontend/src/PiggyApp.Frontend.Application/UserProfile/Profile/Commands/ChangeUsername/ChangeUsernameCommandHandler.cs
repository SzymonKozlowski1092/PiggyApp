using MediatR;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Profile;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Profile.Commands.ChangeUsername;

internal sealed class ChangeUsernameCommandHandler(IProfileApiClient profileApiClient)
    : IRequestHandler<ChangeUsernameCommand, Result<ProfileResponseDto>>
{
    public async Task<Result<ProfileResponseDto>> Handle(ChangeUsernameCommand request, CancellationToken ct)
    {
        var result = await profileApiClient.ChangeUsernameAsync(new ChangeUsernameRequestDto(request.Username), ct);
        if (result.IsSuccess) return Result<ProfileResponseDto>.Success(result.Data!);

        var message = result.ErrorResponse?.Status switch
        {
            400 or 422 => "Nazwa użytkownika musi mieć od 2 do 50 znaków.",
            404 => "Nie znaleziono profilu użytkownika.",
            409 => "Ta nazwa użytkownika jest już zajęta. Wybierz inną.",
            _ => "Nie udało się zmienić nazwy użytkownika. Spróbuj ponownie."
        };
        return Result<ProfileResponseDto>.Failure(result.ToAppError(message, includeServerDetails: false));
    }
}
