using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Services;
using PiggyApp.Shared.Integrations.UserProfileService.Services;
using UserProfile.Grpc;

namespace PiggyApp.Shared.Integrations.UserProfileService.Extensions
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
