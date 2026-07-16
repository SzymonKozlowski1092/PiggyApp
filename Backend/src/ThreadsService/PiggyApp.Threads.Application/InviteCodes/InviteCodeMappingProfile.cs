using AutoMapper;
using PiggyApp.Threads.Application.InviteCodes.Dtos;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.InviteCodes
{
    internal sealed class InviteCodeMappingProfile : Profile
    {
        public InviteCodeMappingProfile()
        {
            CreateMap<InviteCode, InviteCodeResponseDto>()
                .ForMember(
                    destination => destination.Code,
                    options => options.MapFrom(source => source.Code.Value))
                .ForMember(
                    destination => destination.CurrencyCode,
                    options => options.MapFrom(source =>
                        source.CurrencyCode == null
                            ? null
                            : source.CurrencyCode.Value));
        }
    }
}
