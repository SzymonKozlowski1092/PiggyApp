using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.UserProfile.API.Controllers;
using PiggyApp.UserProfile.Application.Extensions;
using PiggyApp.UserProfile.Infrastructure.Extensions;

namespace PiggyApp.UserProfile.API;

public static class UserProfileModule
{
    public static void AddUserProfileModule(this IMvcBuilder mvc, IHostApplicationBuilder builder)
    {
        builder.Services.AddApplication();
        builder.AddInfrastructure();
        mvc.AddApplicationPart(typeof(ProfileController).Assembly);
    }
}
