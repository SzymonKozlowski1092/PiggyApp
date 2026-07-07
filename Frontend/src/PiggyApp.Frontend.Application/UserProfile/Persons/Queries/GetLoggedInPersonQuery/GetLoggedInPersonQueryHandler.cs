using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Persons.Queries.GetLoggedInPersonQuery
{
    internal sealed class GetLoggedInPersonQueryHandler(
        IPersonApiClient personApiClient,
        ISecureStorageService secureStorageService) : IRequestHandler<GetLoggedInPersonQuery, Result<PersonResponseDto>>
    {
        public async Task<Result<PersonResponseDto>> Handle(GetLoggedInPersonQuery request, CancellationToken cancellationToken)
        {
            var userId = await secureStorageService.GetUserIdAsync();
            if (!userId.HasValue)
            {
                return Result<PersonResponseDto>.Failure(
                    new AppError(401, "Sesja wygasła. Zaloguj się ponownie."));
            }

            var apiResult = await personApiClient.GetByIdAsync(
                userId.Value, 
                cancellationToken);

            if (!apiResult.IsSuccess)
            {
                return Result<PersonResponseDto>.Failure(
                    apiResult.ToAppError("Nie udało się pobrać danych osoby. Spróbuj ponownie za chwilę."));
            }

            return Result<PersonResponseDto>.Success(apiResult.Data!);
        }
    }
}
