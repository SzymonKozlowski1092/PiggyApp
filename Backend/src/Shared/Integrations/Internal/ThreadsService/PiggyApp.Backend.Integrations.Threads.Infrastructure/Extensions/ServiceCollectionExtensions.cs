using Microsoft.Extensions.DependencyInjection;

namespace PiggyApp.Backend.Integrations.ThreadsService.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddThreadMemberClient(this IServiceCollection services) 
        {
            //services.AddGrpcClient<ThreadMembers.ThreadMembersGrpcClient>(options =>
            //{
            //    options.Address = new Uri("https://threads-api");
            //});
            //services.AddScoped<IThreadMemberClient, ThreadMemberGrpcClient>();
        }
    }
}
