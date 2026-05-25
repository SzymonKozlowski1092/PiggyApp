using PiggyApp.Identity.API.GrpcServices;

namespace PiggyApp.Identity.API.Extensions
{
    public static class GrpcWebApplicationExtension
    {
        public static WebApplication AddGrpc(this WebApplication app)
        {
            app.MapGrpcService<UsersGrpcService>();

            app.MapGet("/", () => "gRPC UsersService is running");

            return app;
        }
    }
}
