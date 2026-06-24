using AutoMapper;
using PiggyApp.Threads.Application.Threads.Groups.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.Threads.Groups
{
    internal sealed class GroupThreadMappingProfile : Profile
    {
        public GroupThreadMappingProfile()
        {
            CreateMap<GroupThread, GroupThreadPreviewResponseDto>()
                .ForMember(destination => destination.Name, options => options.MapFrom(source => source.Name.Value))
                .ForMember(destination => destination.AvatarUrl, options => options.MapFrom(source => source.AvatarUrl == null ? null : source.AvatarUrl.Value))
                .ForMember(destination => destination.CurrencyCode, options => options.MapFrom(source => source.CurrencyCode.Value));

            CreateMap<GroupThread, GroupThreadResponseDto>()
                .ForMember(x => x.Name, o => o.MapFrom(x => x.Name.Value))
                .ForMember(x => x.CurrencyCode, o => o.MapFrom(x => x.CurrencyCode.Value));
        }
    }
}
