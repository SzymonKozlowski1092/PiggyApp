using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Requests;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Persons.Commands.CreatePerson
{
    internal sealed class CreatePersonCommandHandler(
        IPersonApiClient personApiClient,
        ISecureStorageService secureStorageService) : IRequestHandler<CreatePersonCommand, Result<PersonResponseDto>>
    {
        public async Task<Result<PersonResponseDto>> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            var userId = await secureStorageService.GetUserIdAsync();
            if (!userId.HasValue)
            {
                return Result<PersonResponseDto>.Failure(
                    new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
            }

            var createPersonRequest = new CreatePersonRequestDto(
                userId.Value,
                request.FirstName,
                request.LastName,
                request.DateOfBirth);

            var result = await personApiClient.CreateAsync(createPersonRequest, cancellationToken);
            if (!result.IsSuccess)
            {
                if (result.BuildValidationMessage(out var validationErrorMessage))
                {
                    return Result<PersonResponseDto>.Failure(new AppError(400, validationErrorMessage));
                }
                return Result<PersonResponseDto>.Failure(
                    result.ToAppError("Nie udało się zapisać danych osoby. Spróbuj ponownie za chwilę."));
            }

            return Result<PersonResponseDto>.Success(result.Data!);
        }
    }
}
