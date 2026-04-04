using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Application.Abstractions;
using PiggyApp.Application.Abstractions.Authentication;
using PiggyApp.Application.Abstractions.Persistence;
using PiggyApp.Application.Abstractions.Security;
using PiggyApp.Application.Authentication.Dtos;
using PiggyApp.Application.Common.Results;
using PiggyApp.Application.Common.Results.CommandErrors.Errors;
using PiggyApp.Domain.Constants;
using PiggyApp.Domain.Entities;
using PiggyApp.Domain.Repositories;

namespace PiggyApp.Application.Authentication.Commands.Login
{
    internal class LoginCommandHandler(
        ISessionsRepository sessionsRepository,
        IUsersRepository usersRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasherService passwordHasherService,
        IDateTimeProvider dateTimeProvider,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService,
        IAuthTokensConfiguration jwtConfiguration,
        ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, CommandResult<AuthResponseDto>>
    {
        public async Task<CommandResult<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling LoginCommand for email: {Email}, deviceId: {DeviceId}", request.Email, request.DeviceId);
            
            var user = await usersRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user is null) 
            {
                logger.LogWarning("Login failed: User with email {Email} not found.", request.Email);
                return CommandResult<AuthResponseDto>
                    .Failure(new Unauthorized("Invalid email or password."));
            }
            if(!passwordHasherService.Verify(user, user.PasswordHash, request.Password))
            {
                logger.LogWarning("Login failed: Invalid password for email {Email}.", request.Email);
                
                user.FailedLoginAttempts += 1;
                
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return CommandResult<AuthResponseDto>
                    .Failure(new Unauthorized("Invalid email or password."));
            }
            user.FailedLoginAttempts = 0;

            if (user.Status != AccountStatus.Active)
            {
                logger.LogWarning("Login failed: User with email {Email} is not active.", request.Email);
                return CommandResult<AuthResponseDto>
                    .Failure(new Forbidden($"Account is {user.Status.ToString()}."));
            }

            var now = dateTimeProvider.UtcNow;

            var refreshToken = refreshTokenService.GenerateRefreshToken();

            user.LastLogin = now;

            var activeSession = await sessionsRepository
                .GetActiveByUserIdAndDeviceIdAsync(user.Id, request.DeviceId, cancellationToken);

            var session = new Session
            {
                UserId = user.Id,
                RefreshTokenHash = refreshTokenService.ComputeHash(refreshToken),
                CreatedAt = now,
                ExpiresAt = now.AddDays(jwtConfiguration.RefreshTokenExpirationDays),
                LastUsedAt = now,
                DeviceId = request.DeviceId,
                IpAddress = request.IpAddress,
                UserAgent = request.UserAgent,
                ClientType = request.ClientType
            };

            var accessToken = jwtTokenService.GenerateAccessToken(user);

            await sessionsRepository.CreateSessionAsync(session, cancellationToken);
            
            if (activeSession is not null)
            {
                activeSession.RevokedAt = now;
                activeSession.LastUsedAt = now;
                activeSession.ReplacedBySessionId = session.Id;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return CommandResult<AuthResponseDto>.Success(new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = now.AddMinutes(jwtConfiguration.AccessTokenExpirationMinutes),
                RefreshTokenExpiresAt = session.ExpiresAt,
                SessionId = session.Id
            });
        }
    }
}
