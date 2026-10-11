using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Services;
using PiggyApp.Backend.Integrations.UserProfileService.Infrastructure.Services;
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
            services.AddScoped<IProfileService, ProfileService>();
        }
    }
}
