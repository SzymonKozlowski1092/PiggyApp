using AutoMapper;
using PiggyApp.Application.Authentication.Commands.Login;
using PiggyApp.Application.Authentication.Commands.RegisterUser;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Application.Authentication
{
    internal class AuthenticationMappingProfile : Profile
    {
        public AuthenticationMappingProfile()
        {
            CreateMap<RegisterUserCommand, Person>()
                .ForMember(d => d.UserId, opt => opt.Ignore())
                .ForMember(d => d.User, opt => opt.Ignore());
            
            CreateMap<RegisterUserCommand, UserProfile>()
                .ForMember(d => d.UserId, opt => opt.Ignore())
                .ForMember(d => d.User, opt => opt.Ignore());
            
            CreateMap<RegisterUserCommand, UserPreferences>()
                .ForMember(d => d.UserId, opt => opt.Ignore())
                .ForMember(d => d.User, opt => opt.Ignore());

            CreateMap<RegisterUserCommand, User>()
                .ForMember(d => d.Person, opt => opt.MapFrom(src => src))
                .ForMember(d => d.Profile, opt => opt.MapFrom(src => src))
                .ForMember(d => d.Preferences, opt => opt.MapFrom(src => src));
        }
    }
}
