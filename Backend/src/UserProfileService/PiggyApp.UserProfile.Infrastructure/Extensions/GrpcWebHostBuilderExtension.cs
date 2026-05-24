using IdentityService.Grpc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace PiggyApp.UserProfile.API.Extensions
{
    public static class GrpcWebHostBuilderExtension
    {
        public static void AddGrpcClients(this IHostApplicationBuilder builder)
        {
            builder.Services.AddGrpcClient<UsersGrpc.UsersGrpcClient>(options =>
            {
                options.Address = new Uri("https://identity-api");
            });
        }
    }
}
