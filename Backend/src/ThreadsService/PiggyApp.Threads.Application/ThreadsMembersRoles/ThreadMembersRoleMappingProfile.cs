using AutoMapper;
using PiggyApp.Threads.Application.ThreadMembersRoles.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.ThreadMembersRoles
{
    public sealed class ThreadMembersRoleMappingProfile : Profile
    {
        public ThreadMembersRoleMappingProfile()
        {
            CreateMap<ThreadMemberRole, ThreadMemberRoleResponseDto>();
        }
    }
}
