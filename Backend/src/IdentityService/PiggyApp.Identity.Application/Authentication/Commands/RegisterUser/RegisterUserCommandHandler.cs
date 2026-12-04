using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;

namespace PiggyApp.Identity.Application.Authentication.Commands.RegisterUser
{
    public sealed class RegisterUserCommandHandler(
        ILogger<RegisterUserCommandHandler> logger,
        IUsersRepository usersRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        IPasswordHasherService passwordHasher) : IRequestHandler<RegisterUserCommand, ApplicationResult<Guid>>
    {
        public async Task<ApplicationResult<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if(await usersRepository.ExistsByEmailAsync(request.Email))
            {
                logger.LogWarning("Attempt to register with already existing email {Email}", request.Email);
                return ApplicationResult<Guid>.Failure(new Conflict("A user with this email already exists."));
            }

            logger.LogInformation("Creating user with email {Email}", request.Email);

            var user = new User();

            user.Email = request.Email;
            user.PasswordHash = passwordHasher.Hash(user, request.Password);
            user.CreatedAt = dateTimeProvider.UtcNow;
            user.UpdatedAt = dateTimeProvider.UtcNow;

            var userId = await usersRepository.CreateAsync(user);
            logger.LogInformation("User created with ID {UserId}", userId);

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (EmailAlreadyInUseException)
            {
                return ApplicationResult<Guid>.Failure(new Conflict("A user with this email already exists."));
            }

            return ApplicationResult<Guid>.Success(userId);
        }
    }
}
