using ThreadsService.Grpc.Models;
using AbstractionModels = PiggyApp.Shared.Abstractions.Communication.ThreadsService.Models.ThreadType;

namespace PiggyApp.Shared.Integrations.ThreadsService.Mappers;

internal static class ThreadTypeMapper
{
    extension(ThreadTypeResponsePreviewDto grpcModel)
    {
        internal AbstractionModels.ThreadTypeResponsePreviewDto ToApplicationResponse() =>
            new(grpcModel.Id, grpcModel.Code, grpcModel.Name);
    }
}
