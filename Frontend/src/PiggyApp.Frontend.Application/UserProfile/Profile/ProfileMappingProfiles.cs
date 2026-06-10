using PiggyApp.Frontend.Application.UserProfile.Profile.Commands.CreateProfile;
using PiggyApp.Frontend.Contracts.UserProfile.Profile.Requests;

namespace PiggyApp.Frontend.Application.UserProfile.Profile
{
    internal class ProfileMappingProfiles : AutoMapper.Profile
    {
        public ProfileMappingProfiles()
        {
            CreateMap<CreateProfileCommand, CreateProfileRequestDto>();
        }
    }
}
