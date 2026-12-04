using MediatR;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Persons.Commands.ChangePerson;

internal sealed class ChangePersonCommandHandler(IPersonApiClient personApiClient)
    : IRequestHandler<ChangePersonCommand, Result<PersonResponseDto>>
{
    public async Task<Result<PersonResponseDto>> Handle(ChangePersonCommand request, CancellationToken ct)
    {
        var result = await personApiClient.ChangeAsync(
            new ChangePersonRequestDto(request.FirstName, request.LastName, request.DateOfBirth), ct);
        if (result.IsSuccess) return Result<PersonResponseDto>.Success(result.Data!);

        var message = result.ErrorResponse?.Status switch
        {
            400 or 422 => "Sprawdź imię, nazwisko i datę urodzenia.",
            404 => "Nie znaleziono danych personalnych konta.",
            _ => "Nie udało się zapisać danych personalnych. Spróbuj ponownie."
        };
        return Result<PersonResponseDto>.Failure(result.ToAppError(message, includeServerDetails: false));
    }
}
