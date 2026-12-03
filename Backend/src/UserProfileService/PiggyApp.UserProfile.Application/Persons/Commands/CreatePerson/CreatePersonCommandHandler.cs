using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Persons.Commands.CreatePerson
{
    internal sealed class CreatePersonCommandHandler(
        IUsersService usersService,
        IUserContext userContext,
        IPersonsRepository personsRepository,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        ILogger<CreatePersonCommandHandler> logger) : IRequestHandler<CreatePersonCommand, ApplicationResult<PersonResponseDto>>
    {
        public async Task<ApplicationResult<PersonResponseDto>> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling CreatePersonCommand for user {UserId}", request.UserId);

            if (!userContext.IsAuthenticated) 
            {
                logger.LogWarning("Unauthorized attempt to create a person for user {UserId}", request.UserId);
                return ApplicationResult<PersonResponseDto>.Failure(
                    new Unauthorized("User is not authenticated"));
            }

            var userExistsResult = await usersService.IsUserExistAsync(request.UserId, cancellationToken);
            if (userExistsResult.IsFailure) 
            {
                logger.LogWarning("User {UserId} not found when attempting to create a person", request.UserId);
                return ApplicationResult<PersonResponseDto>.Failure(userExistsResult.Error ?? 
                    new NotFound($"User {request.UserId} not found"));
            }

            if(userContext.UserId != request.UserId) 
            {
                logger.LogWarning("User {UserId} attempted to create a person for user {TargetUserId}", userContext.UserId, request.UserId);
                return ApplicationResult<PersonResponseDto>.Failure(
                    new Forbidden("Users can only create a person for themselves"));
            }

            if(await personsRepository.ExistsByIdAsync(request.UserId, cancellationToken))
            {
                logger.LogWarning("Person for user {UserId} already exists", request.UserId);
                return ApplicationResult<PersonResponseDto>.Failure(
                    new Conflict($"Person for user {request.UserId} already exists"));
            }

            var createPersonResult = Person.Create(
                request.UserId, 
                request.FirstName, 
                request.LastName, 
                request.DateOfBirth, 
                DateOnly.FromDateTime(dateTimeProvider.UtcNow.DateTime));
            if (createPersonResult.IsFailure) 
            {
                logger.LogWarning(
                    "|Failed to create person for user {userId}| Code {code} | Message {message} |", 
                    request.UserId, 
                    createPersonResult.Error!.Code,
                    createPersonResult.Error!.Message);
                return createPersonResult.ToFailureApplicationResult<PersonResponseDto>();
            }

            await personsRepository.CreateAsync(createPersonResult.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<PersonResponseDto>
                .Success(mapper.Map<PersonResponseDto>(createPersonResult.Value));
        }
    }
}
