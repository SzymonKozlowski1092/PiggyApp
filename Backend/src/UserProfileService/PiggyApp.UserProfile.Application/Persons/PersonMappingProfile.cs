using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Application.Persons
{
    internal sealed class PersonMappingProfile : AutoMapper.Profile
    {
        public PersonMappingProfile()
        {
            CreateMap<Person, PersonResponseDto>();
        }
    }
}
