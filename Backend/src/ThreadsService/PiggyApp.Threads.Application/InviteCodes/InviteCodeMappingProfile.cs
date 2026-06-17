using AutoMapper;
using PiggyApp.Threads.Application.InviteCodes.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.InviteCodes
{
    internal sealed class InviteCodeMappingProfile : Profile
    {
        public InviteCodeMappingProfile()
        {
            CreateMap<InviteCode, InviteCodeResponseDto>()
                .ForMember(dest => dest.Code, c => c.MapFrom(src => src.Code.Value));
        }
    }
}
