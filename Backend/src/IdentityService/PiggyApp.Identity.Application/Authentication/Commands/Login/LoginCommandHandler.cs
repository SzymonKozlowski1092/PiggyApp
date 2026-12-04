using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Utils.Application.Abstractions.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Identity.Application.Abstractions.Authentication;
using PiggyApp.Identity.Application.Abstractions.Persistence;
using PiggyApp.Identity.Application.Abstractions.Security;
using PiggyApp.Identity.Application.Authentication.Dtos;
using PiggyApp.Identity.Domain.Constants;
using PiggyApp.Identity.Domain.Entities;
using PiggyApp.Identity.Domain.Repositories;

namespace PiggyApp.Identity.Application.Authentication.Commands.Login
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
        ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, ApplicationResult<AuthResponseDto>>
    {
        public async Task<ApplicationResult<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling LoginCommand for email: {Email}, deviceId: {DeviceId}", request.Email, request.DeviceId);

            var userId = await usersRepository.GetIdByEmailAsync(request.Email, cancellationToken);
            if (userId is null)
            {
                logger.LogWarning("Login failed: User with email {Email} not found.", request.Email);
                return ApplicationResult<AuthResponseDto>.Failure(new Unauthorized("Invalid email or password."));
            }

            return await unitOfWork.ExecuteForUserAsync(userId.Value,
                ct => SignInAsync(userId.Value, request, ct), cancellationToken);
        }

        private async Task<ApplicationResult<AuthResponseDto>> SignInAsync(
            Guid userId, LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await usersRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user is null || user.Id != userId)
            {
                logger.LogWarning("Login failed: User with email {Email} not found.", request.Email);
                return ApplicationResult<AuthResponseDto>
                    .Failure(new Unauthorized("Invalid email or password."));
            }
            if(!passwordHasherService.Verify(user, user.PasswordHash, request.Password))
            {
                logger.LogWarning("Login failed: Invalid password for email {Email}.", request.Email);
                
                user.FailedLoginAttempts += 1;
                
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return ApplicationResult<AuthResponseDto>
                    .Failure(new Unauthorized("Invalid email or password."));
            }
            user.FailedLoginAttempts = 0;

            if (user.Status != AccountStatus.Active)
            {
                logger.LogWarning("Login failed: User with email {Email} is not active.", request.Email);
                return ApplicationResult<AuthResponseDto>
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

            return ApplicationResult<AuthResponseDto>.Success(new AuthResponseDto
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
