using PiggyApp.UserProfile.Application.Profiles.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Application.Profiles
{
    internal class ProfileMappingProfile : AutoMapper.Profile
    {
        public ProfileMappingProfile()
        {
            CreateMap<Profile, ProfileResponseDto>()
                .ForCtorParam(
                    nameof(ProfileResponseDto.UserId),
                    opt => opt.MapFrom(src => src.UserId))
                .ForCtorParam(
                    nameof(ProfileResponseDto.Username),
                    opt => opt.MapFrom(src => src.Username.Value));
        }
    }
}
