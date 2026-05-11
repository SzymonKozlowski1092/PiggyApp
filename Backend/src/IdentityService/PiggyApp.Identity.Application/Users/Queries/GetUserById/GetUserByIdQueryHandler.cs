using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Results.Application;
using PiggyApp.Backend.Shared.Results.ApplicationErrors.Errors;
using PiggyApp.Identity.Application.Users.Dtos;
using PiggyApp.Identity.Domain.Repositories;

namespace PiggyApp.Identity.Application.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler(
        ILogger<GetUserByIdQueryHandler> logger,
        IMapper mapper,
        IUsersRepository usersRepository) : IRequestHandler<GetUserByIdQuery, ApplicationResult<UserDto?>>
    {
        public async Task<ApplicationResult<UserDto?>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {RequestName} with UserId: {UserId}", nameof(GetUserByIdQuery), request.Id);
            var user = await usersRepository.GetByIdAsync(request.Id);
            
            return user is null ? 
                ApplicationResult<UserDto?>.Failure(new NotFound($"User with id: {request.Id} not found")) : 
                ApplicationResult<UserDto?>.Success(mapper.Map<UserDto>(user));
        }
    }
}
