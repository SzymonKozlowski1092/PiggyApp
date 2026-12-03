using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Identity.API.Controllers;
using PiggyApp.Identity.Application.Extensions;
using PiggyApp.Identity.Infrastructure.Extensions;

namespace PiggyApp.Identity.API;

public static class IdentityModule
{
    public static void AddIdentityModule(this IMvcBuilder mvc, IHostApplicationBuilder builder)
    {
        builder.Services.AddApplication();
        builder.AddInfrastructure();
        mvc.AddApplicationPart(typeof(UserController).Assembly);
    }
}
