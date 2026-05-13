using PiggyApp.Backend.Shared.Application.Domain.Results;
using PiggyApp.UserProfile.Domain.Errors;

namespace PiggyApp.UserProfile.Domain.Entities
{
    public sealed class UserPreferences
    {
        public Guid UserId { get; private set; }

        public int CurrencyId { get; private set; }
        public Currency Currency { get; private set; } = null!;

        public int LanguageId { get; private set; }
        public Language Language { get; private set; } = null!;

        private UserPreferences() { }

        private UserPreferences(Guid userId, int currencyId, int languageId)
        {
            UserId = userId;
            CurrencyId = currencyId;
            LanguageId = languageId;
        }

        public static DomainResult<UserPreferences> Create(
            Guid userId,
            int currencyId,
            int languageId)
        {
            if (userId == Guid.Empty)
            {
                return DomainResult<UserPreferences>.Failure(
                    DomainErrors.UserPreferences.UserIdRequired());
            }

            if (currencyId <= 0)
            {
                return DomainResult<UserPreferences>.Failure(
                    DomainErrors.UserPreferences.CurrencyRequired());
            }

            if (languageId <= 0)
            {
                return DomainResult<UserPreferences>.Failure(
                    DomainErrors.UserPreferences.LanguageRequired());
            }

            return DomainResult<UserPreferences>.Success(
                new UserPreferences(userId, currencyId, languageId));
        }

        public DomainResult<UserPreferences> ChangeCurrency(int currencyId)
        {
            if (currencyId <= 0)
            {
                return DomainResult<UserPreferences>.Failure(
                    DomainErrors.UserPreferences.CurrencyRequired());
            }

            CurrencyId = currencyId;

            return DomainResult<UserPreferences>.Success(this);
        }

        public DomainResult<UserPreferences> ChangeLanguage(int languageId)
        {
            if (languageId <= 0)
            {
                return DomainResult<UserPreferences>.Failure(
                    DomainErrors.UserPreferences.LanguageRequired());
            }

            LanguageId = languageId;

            return DomainResult<UserPreferences>.Success(this);
        }
    }
}