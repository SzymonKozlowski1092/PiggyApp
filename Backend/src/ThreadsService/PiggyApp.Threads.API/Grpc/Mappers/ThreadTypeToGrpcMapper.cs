using AppDtos = PiggyApp.Threads.Application.ThreadTypes.Dtos.Responses;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Threads.API.Grpc.Mappers
{
    internal static class ThreadTypeToGrpcMapper
    {
        extension(AppDtos.ThreadTypeResponsePreviewDto dto)
        {
            internal ThreadTypeResponsePreviewDto ToGrpc() =>
                new ThreadTypeResponsePreviewDto()
                {
                    Id = dto.Id,
                    Code = dto.Code,
                    Name = dto.Name
                };
        }
    }
}
