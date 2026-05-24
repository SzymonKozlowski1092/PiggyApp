using PiggyApp.UserProfile.Application.Persons.Dtos.Responses;
using PiggyApp.UserProfile.Domain.Entities;

namespace PiggyApp.UserProfile.Application.Persons
{
    internal sealed class PersonMappingProfile : AutoMapper.Profile
    {
        public PersonMappingProfile()
        {
            CreateMap<Person, PersonResponseDto>()
                .ForCtorParam(
                    nameof(PersonResponseDto.UserId),
                    opt => opt.MapFrom(src => src.UserId))
                .ForCtorParam(
                    nameof(PersonResponseDto.FirstName),
                    opt => opt.MapFrom(src => src.FullName.FirstName))
                .ForCtorParam(
                    nameof(PersonResponseDto.LastName),
                    opt => opt.MapFrom(src => src.FullName.LastName))
                .ForCtorParam(
                    nameof(PersonResponseDto.DateOfBirth),
                    opt => opt.MapFrom(src => src.DateOfBirth.Value));
        }
    }
}
