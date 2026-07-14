using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Threads.Application.Abstractions.Persistance;
using PiggyApp.Threads.Application.Abstractions.Services.GrpcClients;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;
using PiggyApp.Threads.Infrastructure.Repositories;
using PiggyApp.Threads.Infrastructure.Services.Auth;
using PiggyApp.Threads.Infrastructure.Services.GrpcClients;
using PiggyApp.Threads.Infrastructure.Services.Policies;
using System.Security.Cryptography;
using UserProfile.Grpc;

namespace PiggyApp.Threads.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
        {
            builder.Services.AddDbContext<ThreadsDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("piggyapp-threads")));
            builder.EnrichSqlServerDbContext<ThreadsDbContext>();

            builder.Services.AddPersistance();
            builder.Services.AddServices();
            builder.AddGrpcClients();

            var publicKeyPem = builder.Configuration["Jwt:PublicKeyPem"];

            var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);

            var key = new RsaSecurityKey(rsa);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],

                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();

            return builder;
        }

        private static IServiceCollection AddPersistance(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IGroupThreadRepository, GroupThreadRepository>();
            services.AddScoped<IContactThreadRepository, ContactThreadRepository>();
            services.AddScoped<IThreadRepository, ThreadRepository>();
            services.AddScoped<IThreadTypeRepository, ThreadTypeRepository>();
            services.AddScoped<IInviteCodeRepository, InviteCodeRepository>();

            return services;
        }

        private static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<IThreadAuthorizationService, ThreadAuthorizationService>();

            return services;
        }

        public static void AddGrpcClients(this IHostApplicationBuilder builder)
        {
            builder.Services.AddGrpcClient<ProfilesGrpc.ProfilesGrpcClient>(options =>
            {
                options.Address = new Uri("https://user-profile-api");
            });
        }
    }
}
