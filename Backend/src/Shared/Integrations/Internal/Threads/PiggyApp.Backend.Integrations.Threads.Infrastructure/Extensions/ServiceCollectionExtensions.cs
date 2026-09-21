using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Integrations.Threads.Abstractions.Services;
using PiggyApp.Backend.Integrations.Threads.Infrastructure.Services;
using ThreadsService.ThreadMembers.Grpc;

namespace PiggyApp.Backend.Integrations.Threads.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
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
