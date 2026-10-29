using Microsoft.Extensions.DependencyInjection;

using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Integrations.ThreadsService.Services;
using ThreadsService.Grpc.Services;

namespace PiggyApp.Shared.Integrations.ThreadsService.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddThreadClient(this IServiceCollection services)
        {
            services.AddGrpcClient<ThreadsGrpc.ThreadsGrpcClient>(options =>
            {
                options.Address = new Uri("https://threads-api");
            });
            services.AddScoped<IThreadClient, ThreadGrpcClient>();
        }

        public static void AddThreadMemberClient(this IServiceCollection services)
        {
            services.AddGrpcClient<ThreadMembersGrpc.ThreadMembersGrpcClient>(options =>
            {
                options.Address = new Uri("https://threads-api");
            });
            services.AddScoped<IThreadMemberClient, ThreadMemberGrpcClient>();
        }
    }
}
