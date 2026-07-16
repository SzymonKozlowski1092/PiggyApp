using AutoMapper;
using PiggyApp.Threads.Application.ThreadsMembers.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.ThreadsMembers
{
    public sealed class ThreadMembersMappingProfile : Profile
    {
        public ThreadMembersMappingProfile()
        {
            CreateMap<ThreadMember, ThreadMemberResponseDto>()
                .ForMember(dest => dest.DisplayName, x => x.MapFrom(src => src.DisplayName.Value));
        }
    }
}
