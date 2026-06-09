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
            var createPersonRequest = new CreatePersonRequestDto(
                (await secureStorageService.GetUserIdAsync()).Value,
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
                    new AppError(result.ErrorResponse?.Status ?? -1, 
                    result.ErrorResponse?.Detail ?? "Unexpected error occurred :("));
            }

            return Result<PersonResponseDto>.Success(result.Data!);
        }
    }
}
