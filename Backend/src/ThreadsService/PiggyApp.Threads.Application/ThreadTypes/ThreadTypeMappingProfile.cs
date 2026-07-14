using AutoMapper;
using PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using PiggyApp.Threads.Domain.Entities;

namespace PiggyApp.Threads.Application.ThreadTypes
{
    internal sealed class ThreadTypeMappingProfile : Profile
    {
        public ThreadTypeMappingProfile()
        {
            CreateMap<ThreadType, ThreadTypeResponsePreviewDto>();
        }
    }
}
