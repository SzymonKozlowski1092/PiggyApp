using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.Persons.Queries.GetPersonById
{
    internal sealed class GetPersonByIdQueryHandler(
        IPersonsRepository personsRepository,
        IUserContext userContext,
        IMapper mapper,
        ILogger<GetPersonByIdQueryHandler> logger) : IRequestHandler<GetPersonByIdQuery, ApplicationResult<PersonResponseDto>>
    {
        public async Task<ApplicationResult<PersonResponseDto>> Handle(GetPersonByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling GetPersonByIdQuery for UserId: {UserId}", request.UserId);

            if (!userContext.IsAuthenticated)
            {
                logger.LogWarning("Unauthorized access attempt for UserId: {UserId}", request.UserId);
                return ApplicationResult<PersonResponseDto>.Failure(new Unauthorized("User is not authenticated."));
            }

            var person = await personsRepository.GetByIdAsync(request.UserId, cancellationToken);
            if(person is null)
            {
                logger.LogInformation("Person not found for UserId: {UserId}", request.UserId);
                return ApplicationResult<PersonResponseDto>.Failure(new NotFound("Person not found."));
            }

            return ApplicationResult<PersonResponseDto>.Success(mapper.Map<PersonResponseDto>(person));
        }
    }
}
