using Microsoft.EntityFrameworkCore;
using PiggyApp.Backend.Shared.Infrastructure.Extensions;
using PiggyApp.Identity.API.Extensions;
using PiggyApp.Identity.API.Middlewares;
using PiggyApp.Identity.Application.Extensions;
using PiggyApp.Identity.Infrastructure.Extensions;
using PiggyApp.Identity.Infrastructure.Persistence;

namespace PiggyApp.Identity.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
            builder.Services.AddSharedInfrastructure();

            builder.AddPresentation();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
                dbContext.Database.Migrate();
            }

                // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // /swagger || /openapi/v1.json
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ErrorHandlingMiddleware>();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
