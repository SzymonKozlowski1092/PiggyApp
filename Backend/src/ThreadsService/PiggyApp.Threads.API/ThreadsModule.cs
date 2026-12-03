using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Threads.API.Controllers;
using PiggyApp.Threads.Application.Extensions;
using PiggyApp.Threads.Infrastructure.Extensions;

namespace PiggyApp.Threads.API;

public static class ThreadsModule
{
    public static void AddThreadsModule(this IMvcBuilder mvc, IHostApplicationBuilder builder)
    {
        builder.Services.AddApplication();
        builder.AddInfrastructure();
        mvc.AddApplicationPart(typeof(ThreadsController).Assembly);
    }
}
