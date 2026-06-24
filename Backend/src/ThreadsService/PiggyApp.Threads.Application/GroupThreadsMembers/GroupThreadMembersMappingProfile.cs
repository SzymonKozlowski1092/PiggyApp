using AutoMapper;
using PiggyApp.Threads.Application.GroupThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.GroupThreadsMembers
{
    public sealed class GroupThreadMembersMappingProfile : Profile
    {
        public GroupThreadMembersMappingProfile()
        {
            CreateMap<GroupThreadMember, GroupThreadMemberResponseDto>()
                .ForMember(dest => dest.DisplayName, x => x.MapFrom(src => src.DisplayName.Value));
        }
    }
}
