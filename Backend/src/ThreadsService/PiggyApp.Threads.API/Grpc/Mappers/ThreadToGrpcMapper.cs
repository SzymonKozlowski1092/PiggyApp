using Google.Protobuf.WellKnownTypes;
using PiggyApp.Threads.Application.Threads.Dtos;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Threads.API.Grpc.Mappers
{
    internal static class ThreadToGrpcMapper
    {
        extension(ThreadDetailsResponseDto dto)
        {
            internal ThreadDetailsResponse ToGrpc() =>
                new()
                {
                    Id = dto.Id.ToString("D"),
                    Name = dto.Name,
                    CurrencyCode = dto.CurrencyCode,
                    ThreadType = dto.ThreadType.ToGrpc(),
                    UpdatedAt = dto.UpdatedAt.ToTimestamp(),
                    Members = { dto.Members.Select(m => m.ToGrpc()).AsEnumerable() }
                };
        }

        extension(ThreadPreviewResponseDto dto)
        {
            internal ThreadPreviewResponse ToGrpc() =>
                new()
                {
                    Id = dto.Id.ToString("D"),
                    Name = dto.Name,
                    CurrencyCode = dto.CurrencyCode,
                    ThreadType = dto.ThreadType.ToGrpc(),
                    UpdatedAt = dto.UpdatedAt.ToTimestamp()
                };
        }
    }
}
