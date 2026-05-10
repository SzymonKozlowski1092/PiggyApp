using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Common.Results;
using PiggyApp.Identity.Application.Common.Results.CommandErrors.Errors;
using PiggyApp.Identity.Application.Users.Dtos;
using PiggyApp.Identity.Domain.Repositories;

namespace PiggyApp.Identity.Application.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler(
        ILogger<GetUserByIdQueryHandler> logger,
        IMapper mapper,
        IUsersRepository usersRepository) : IRequestHandler<GetUserByIdQuery, CommandResult<UserDto?>>
    {
        public async Task<CommandResult<UserDto?>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {RequestName} with UserId: {UserId}", nameof(GetUserByIdQuery), request.Id);
            var user = await usersRepository.GetByIdAsync(request.Id);
            
            return user is null ? 
                CommandResult<UserDto?>.Failure(new NotFound($"User with id: {request.Id} not found")) : 
                CommandResult<UserDto?>.Success(mapper.Map<UserDto>(user));
        }
    }
}
