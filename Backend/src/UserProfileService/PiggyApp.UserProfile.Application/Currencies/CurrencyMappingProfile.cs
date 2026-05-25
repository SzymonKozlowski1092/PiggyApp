using PiggyApp.UserProfile.Application.Currencies.Dtos;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Application.Currencies
{
    internal sealed class CurrencyMappingProfile : AutoMapper.Profile
    {
        public CurrencyMappingProfile()
        {
            CreateMap<Currency, CurrencyPreviewResponseDto>();
        }
    }
}
