using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Application.Abstractions;
using PiggyApp.Application.Abstractions.Persistence;
using PiggyApp.Application.Abstractions.Security;
using PiggyApp.Application.Common.Results;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;

namespace PiggyApp.Application.Authentication.Commands.RegisterUser
{
    public sealed class RegisterUserCommandHandler(
        ILogger<RegisterUserCommandHandler> logger,
        IMapper mapper,
        IUsersRepository usersRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        IPasswordHasherService passwordHasher) : IRequestHandler<RegisterUserCommand, CommandResult<Guid>>
    {
        public async Task<CommandResult<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if(await usersRepository.ExistsByEmailAsync(request.Email))
            {
                logger.LogWarning("Attempt to register with already existing email {Email}", request.Email);
                return CommandResult<Guid>.Failure("A user with this email already exists.", ErrorType.Conflict);
            }

            logger.LogInformation("Creating user with email {Email}", request.Email);
            var user = mapper.Map<User>(request);
            user.PasswordHash = passwordHasher.Hash(user, request.Password);

            var userId = await usersRepository.CreateAsync(user);
            logger.LogInformation("User created with ID {UserId}", userId);

            await unitOfWork.SaveChangesAsync();

            return CommandResult<Guid>.Success(userId);
        }
    }
}
