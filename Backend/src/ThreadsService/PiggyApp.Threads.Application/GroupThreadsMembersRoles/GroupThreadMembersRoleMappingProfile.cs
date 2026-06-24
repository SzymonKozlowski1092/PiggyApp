using AutoMapper;
using PiggyApp.Threads.Application.GroupThreadMembersRoles.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.GroupThreadMembersRoles
{
    public sealed class GroupThreadMembersRoleMappingProfile : Profile
    {
        public GroupThreadMembersRoleMappingProfile()
        {
            CreateMap<GroupThreadMemberRole, ThreadGroupMemberRoleResponseDto>();
        }
    }
}
