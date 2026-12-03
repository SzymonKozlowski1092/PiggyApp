using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Shared.Utils.Application.Abstractions.Auth;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;
using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Application.Languages.Dtos;
using PiggyApp.UserProfile.Application.UserPreferences.Dtos;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.UserPreferences.Commands
{
    internal sealed class CreateUserPreferencesCommandHandler(
        IUserPreferencesRepository preferencesRepository,
        ICurrenciesRepository currenciesRepository,
        ILanguagesRepository languagesRepository,
        IUserContext userContext,
        IUsersService usersService,
        ILogger<CreateUserPreferencesCommandHandler> logger,
        AutoMapper.IMapper mapper,
        IUnitOfWork unitOfWork) :
        IRequestHandler<CreateUserPreferencesCommand, ApplicationResult<UserPreferencesResponseDto>>
    {
        public async Task<ApplicationResult<UserPreferencesResponseDto>> Handle(CreateUserPreferencesCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {CommandName} for UserId: {UserId}", nameof(CreateUserPreferencesCommand), request.UserId);

            if (!userContext.IsAuthenticated)
            {
                logger.LogWarning("Unauthenticated user attempted to create preferences for UserId: {UserId}", request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(new Unauthorized("User is not authenticated."));
            }

            var userExistsResult = await usersService.IsUserExistAsync(request.UserId);
            if (userExistsResult.IsFailure)
            {
                logger.LogWarning("User with UserId: {UserId} does not exist. Cannot create preferences.", request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(
                    new UnprocessableEntity("User with provided id does not exist. Cannot create preferences."));
            }

            if(request.UserId != userContext.UserId)
            {
                logger.LogWarning("User with UserId: {UserId} attempted to create preferences for another UserId: {TargetUserId}", userContext.UserId, request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(new Forbidden("User cannot create preferences for another user."));
            }

            var currency = await currenciesRepository.GetByCodeAsync(request.CurrencyCode, cancellationToken);
            if (currency is null) 
            {
                logger.LogWarning("Invalid currency code '{CurrencyCode}' provided by UserId: {UserId}", request.CurrencyCode, request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(
                    new UnprocessableEntity($"Currency code '{request.CurrencyCode}' is invalid."));
            }

            var language = await languagesRepository.GetByCodeAsync(request.LanguageCode, cancellationToken);
            if (language is null || !language.IsActive) 
            {
                logger.LogWarning("Invalid language code '{LanguageCode}' provided by UserId: {UserId}", request.LanguageCode, request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(
                    new UnprocessableEntity($"Language code '{request.LanguageCode}' is invalid."));
            }

            if (await preferencesRepository.IsUserPreferencesExists(request.UserId))
            {
                logger.LogWarning("User with UserId: {UserId} already has preferences. Cannot create new preferences.", request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(new Conflict("User already has preferences."));
            }

            var createPreferencesResult = Domain.Entities.UserPreferences.Create(request.UserId, currency.Id, language.Id);
            if(createPreferencesResult.IsFailure)
            {
                logger.LogWarning("||CODE: {code} | MESSAGE: {message}||", 
                    createPreferencesResult.Error!.Code, 
                    createPreferencesResult.Error.Message);
                return createPreferencesResult.ToFailureApplicationResult<UserPreferencesResponseDto>();
            }

            await preferencesRepository.CreateAsync(createPreferencesResult.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<UserPreferencesResponseDto>.Success(new UserPreferencesResponseDto(
                createPreferencesResult.Value!.UserId,
                mapper.Map<CurrencyPreviewResponseDto>(currency),
                mapper.Map<LanguagePreviewResponseDto>(language)));
        }
    }
}
