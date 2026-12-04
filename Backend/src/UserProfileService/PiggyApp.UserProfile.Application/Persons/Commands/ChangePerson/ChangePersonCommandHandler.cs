using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Persons.Commands.ChangePerson
{
    internal sealed class ChangePersonCommandHandler(
        IUserContext userContext,
        IPersonsRepository personsRepository,
        IDateTimeProvider dateTimeProvider,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        ILogger<ChangePersonCommandHandler> logger) : IRequestHandler<ChangePersonCommand, ApplicationResult<PersonResponseDto>>
    {
        public async Task<ApplicationResult<PersonResponseDto>> Handle(ChangePersonCommand request, CancellationToken cancellationToken)
        {
            if (!userContext.IsAuthenticated || userContext.UserId is not Guid userId)
            {
                logger.LogWarning("Unauthorized attempt to change person data");
                return ApplicationResult<PersonResponseDto>.Failure(new Unauthorized("User is not authenticated."));
            }

            logger.LogInformation("Handling ChangePersonCommand for UserId: {UserId}", userId);

            var person = await personsRepository.GetByIdAsync(userId, cancellationToken);
            if (person is null)
            {
                logger.LogInformation("Person not found for UserId: {UserId}", userId);
                return ApplicationResult<PersonResponseDto>.Failure(new NotFound("Person not found."));
            }

            var changeResult = person.ChangePersonalData(
                request.FirstName,
                request.LastName,
                request.DateOfBirth,
                DateOnly.FromDateTime(dateTimeProvider.UtcNow.DateTime));
            if (changeResult.IsFailure)
            {
                logger.LogWarning("Failed to change person data for UserId: {UserId}. Error: {ErrorCode}",
                    userId, changeResult.Error!.Code);
                return changeResult.ToFailureApplicationResult<PersonResponseDto>();
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<PersonResponseDto>.Success(mapper.Map<PersonResponseDto>(person));
        }
    }
}
