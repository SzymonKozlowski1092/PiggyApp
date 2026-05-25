using MediatR;
using Microsoft.Extensions.Logging;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Application.Results.Errors;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Application.Languages.Dtos;
using PiggyApp.UserProfile.Application.UserPreferences.Dtos;
using PiggyApp.UserProfile.Domain.Repositories;

namespace PiggyApp.UserProfile.Application.UserPreferences.Queries.GetUserPreferencesById
{
    internal sealed class GetUserPreferencesByIdQueryHandler(
        IUserPreferencesRepository preferencesRepository,
        ICurrenciesRepository currenciesRepository,
        ILanguagesRepository languagesRepository,
        IUserContext userContext,
        ILogger<GetUserPreferencesByIdQueryHandler> logger,
        AutoMapper.IMapper mapper,
        IUnitOfWork unitOfWork):
        IRequestHandler<GetUserPreferencesByIdQuery, ApplicationResult<UserPreferencesResponseDto>>
    {
        public async Task<ApplicationResult<UserPreferencesResponseDto>> Handle(GetUserPreferencesByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling {RequestName} for UserId: {UserId}", nameof(GetUserPreferencesByIdQuery), request.UserId);

            if (!userContext.IsAuthenticated)
            {
                logger.LogWarning("Unauthorized access attempt to {RequestName} for UserId: {UserId}", nameof(GetUserPreferencesByIdQuery), request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(new Unauthorized("User is not authenticated."));
            }
            if(userContext.UserId != request.UserId)
            {
                logger.LogWarning("Forbidden access attempt to {RequestName} for UserId: {UserId} by UserId: {CurrentUserId}", nameof(GetUserPreferencesByIdQuery), request.UserId, userContext.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(new Forbidden("User does not have permission to access these preferences."));
            }

            var preferences = await preferencesRepository.GetByUserIdAsync(request.UserId, cancellationToken);
            if (preferences is null)
            {
                logger.LogWarning("User preferences not found for UserId: {UserId}", request.UserId);
                return ApplicationResult<UserPreferencesResponseDto>.Failure(new NotFound("User preferences not found."));
            }

            var isCurrencyOrLanguageNotValid = false;

            var currency = await currenciesRepository.GetByIdAsync(preferences.CurrencyId, cancellationToken);
            if(currency is null)
            {
                logger.LogError("Currency not found for CurrencyId: {CurrencyId} in {RequestName} for UserId: {UserId}", preferences.CurrencyId, nameof(GetUserPreferencesByIdQuery), request.UserId);

                isCurrencyOrLanguageNotValid = true;

                var defaultCurrency = await currenciesRepository.GetDefaultAsync(cancellationToken);
                preferences.ChangeCurrency(defaultCurrency.Id);
            }

            var language = await languagesRepository.GetByIdAsync(preferences.LanguageId, cancellationToken);
            if (language is null)
            {
                logger.LogError("Language not found for LanguageId: {LanguageId} in {RequestName} for UserId: {UserId}", preferences.LanguageId, nameof(GetUserPreferencesByIdQuery), request.UserId);

                isCurrencyOrLanguageNotValid = true;

                var defaultLanguage = await languagesRepository.GetDefaultAsync(cancellationToken);
                preferences.ChangeLanguage(defaultLanguage.Id);
            }

            if (isCurrencyOrLanguageNotValid)
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var currencyDto = mapper.Map<CurrencyPreviewResponseDto>(currency);
            var languageDto = mapper.Map<LanguagePreviewResponseDto>(language);

            return ApplicationResult<UserPreferencesResponseDto>.Success(
                new UserPreferencesResponseDto(preferences.UserId, currencyDto, languageDto));
        }
    }
}
