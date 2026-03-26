using AutoMapper;
using PiggyApp.Application.Users.Dtos;
using PiggyApp.Domain.Entities;

namespace PiggyApp.Application.Users
{
    internal class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}
