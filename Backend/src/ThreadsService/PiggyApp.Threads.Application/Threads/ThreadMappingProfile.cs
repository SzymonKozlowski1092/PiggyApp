using AutoMapper;
using PiggyApp.Threads.Application.Threads.Dtos.Responses;

namespace PiggyApp.Threads.Application.Threads
{
    internal sealed class ThreadMappingProfile : Profile
    {
        public ThreadMappingProfile()
        {
            CreateMap<Domain.Entities.Thread, ThreadPreviewResponseDto>();
        }
    }
}
