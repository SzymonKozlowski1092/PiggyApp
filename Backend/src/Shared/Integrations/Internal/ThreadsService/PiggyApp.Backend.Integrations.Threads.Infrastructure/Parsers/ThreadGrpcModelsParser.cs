using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.Thread;
using PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadMember;
using PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Mappers;
using ThreadsService.Grpc.Models;

namespace PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Parsers
{
    internal static class ThreadGrpcModelsParser
    {
        extension(ThreadPreviewResponse grpcModel)
        {
            public bool TryParse(out ThreadPreviewResponseDto? dto)
            {
                dto = null;

                if (!Guid.TryParse(grpcModel.Id, out var id))
                    return false;

                try
                {
                    dto = new ThreadPreviewResponseDto(
                        id,
                        grpcModel.Name,
                        grpcModel.CurrencyCode,
                        grpcModel.ThreadType.ToApplicationResponse(),
                        grpcModel.UpdatedAt.ToDateTimeOffset());
                }
                catch (InvalidOperationException)
                {
                    return false;
                }

                return true;
            }
        }

        extension(ThreadDetailsResponse grpcModel)
        {
            public bool TryParse(out ThreadDetailsResponseDto? applicationResponse)
            {
                applicationResponse = null;

                if (!Guid.TryParse(grpcModel.Id, out var id))
                    return false;

                var memberList = new List<ThreadMemberResponseDto>();
                foreach (var member in grpcModel.Members)
                {
                    if (!member.TryParse(out var memberApplicationResponse))
                        return false;
                    memberList.Add(memberApplicationResponse!);
                }

                try
                {
                    applicationResponse = new ThreadDetailsResponseDto(
                        id,
                        grpcModel.Name,
                        grpcModel.CurrencyCode,
                        grpcModel.ThreadType.ToApplicationResponse(),
                        grpcModel.UpdatedAt.ToDateTimeOffset(),
                        memberList);
                }
                catch (InvalidOperationException)
                {
                    return false;
                }

                return true;
            }
        }
    }
}
