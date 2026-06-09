using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Abstractions.UserProfile.Person;
using PiggyApp.Frontend.Application.Common.Result;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Responses;

namespace PiggyApp.Frontend.Application.UserProfile.Persons.Queries
{
    internal sealed class GetPersonByIdQueryHandler(
        IPersonApiClient personApiClient,
        ISecureStorageService secureStorageService) : IRequestHandler<GetLoggedInPersonQuery, Result<PersonResponseDto>>
    {
        public async Task<Result<PersonResponseDto>> Handle(GetLoggedInPersonQuery request, CancellationToken cancellationToken)
        {
            var apiResult = await personApiClient.GetByIdAsync(
                (await secureStorageService.GetUserIdAsync()).Value, 
                cancellationToken);

            if (!apiResult.IsSuccess)
            {
                var error = apiResult.ErrorResponse;
                if (error is null)
                {
                    return Result<PersonResponseDto>.Failure(new AppError(-1, "An unknown error occurred."));
                }

                return Result<PersonResponseDto>.Failure(new AppError(
                    error.Status ?? -1,
                    error.Detail ?? "An error occurred while fetching the person."));
            }

            return Result<PersonResponseDto>.Success(apiResult.Data!);
        }
    }
}
