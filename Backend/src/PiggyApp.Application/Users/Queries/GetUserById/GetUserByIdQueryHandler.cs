using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Application.Users.Dtos;
using PiggyApp.Domain.Repositories;

namespace PiggyApp.Application.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler(
        ILogger<GetUserByIdQueryHandler> logger,
        IMapper mapper,
        IUsersRepository usersRepository) : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {RequestName} with Id: {Id}", nameof(GetUserByIdQuery), request.Id);
            var user = await usersRepository.GetByIdAsync(request.Id);

            return user is null ? null : mapper.Map<UserDto>(user);
        }
    }
}
