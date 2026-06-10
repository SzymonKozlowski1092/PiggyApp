using PiggyApp.Frontend.Application.UserProfile.Persons.Commands.CreatePerson;
using PiggyApp.Frontend.Contracts.UserProfile.Person.Requests;

namespace PiggyApp.Frontend.Application.UserProfile.Persons
{
    internal sealed class PersonMappingProfiles : AutoMapper.Profile
    {
        public PersonMappingProfiles() 
        {
            CreateMap<CreatePersonCommand, CreatePersonRequestDto>();
        }
    }
}
