using PiggyApp.UserProfile.Application.Languages.Dtos;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Application.Languages
{
    internal sealed class LanguageMappingProfile : AutoMapper.Profile
    {
        public LanguageMappingProfile()
        {
            CreateMap<Language, LanguagePreviewResponseDto>();
        }
    }
}
