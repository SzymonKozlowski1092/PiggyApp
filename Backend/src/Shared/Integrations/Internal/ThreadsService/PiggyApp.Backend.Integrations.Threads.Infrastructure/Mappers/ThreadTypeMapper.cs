using ThreadsService.Grpc.Models;
using AbstractionModels = PiggyApp.Backend.Integrations.ThreadsService.Abstractions.Models.ThreadType;

namespace PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Mappers;

internal static class ThreadTypeMapper
{
    extension(ThreadTypeResponsePreviewDto grpcModel)
    {
        internal AbstractionModels.ThreadTypeResponsePreviewDto ToApplicationResponse() =>
            new(grpcModel.Id, grpcModel.Code, grpcModel.Name);
    }
}
