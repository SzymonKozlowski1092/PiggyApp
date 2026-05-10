using AutoMapper;
using PiggyApp.Identity.Application.Users.Dtos;
using PiggyApp.Identity.Domain.Entities;

namespace PiggyApp.Identity.Application.Users
{
    internal class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}
