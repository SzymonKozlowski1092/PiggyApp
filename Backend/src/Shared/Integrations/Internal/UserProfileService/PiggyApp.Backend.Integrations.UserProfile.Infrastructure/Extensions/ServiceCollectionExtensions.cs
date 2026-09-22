using Microsoft.Extensions.DependencyInjection;
using UserProfile.Grpc;

namespace PiggyApp.Backend.Integrations.UserProfileService.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddProfileClient(this IServiceCollection services)
        {
            services.AddGrpcClient<ProfilesGrpc.ProfilesGrpcClient>(options =>
            {
                options.Address = new Uri("https://user-profile-api");
            });
        }
    }
}
