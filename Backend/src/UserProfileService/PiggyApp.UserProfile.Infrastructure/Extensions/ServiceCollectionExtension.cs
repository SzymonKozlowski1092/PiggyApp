using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PiggyApp.Identity.Infrastructure.Repository;
using PiggyApp.UserProfile.Application.Abstractions.Persistence;
using PiggyApp.UserProfile.Domain.Repositories;
using PiggyApp.UserProfile.Infrastructure.Persistence;
using System.Security.Cryptography;

namespace PiggyApp.UserProfile.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("PiggyAppDb");

            services.AddDbContext<UserProfileDbContext>(options =>
                options.UseSqlServer(
                        connectionString));

            var publicKeyPath = configuration["Jwt:PublicKeyPath"];

            var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(publicKeyPath!).ToCharArray());

            var key = new RsaSecurityKey(rsa);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Jwt:Issuer"],

                        ValidateAudience = true,
                        ValidAudience = configuration["Jwt:Audience"],

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
            services.AddAuthorization();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPersonsRepository, PersonsRepository>();
            services.AddScoped<IUserProfilesRepository, UserProfilesRepository>();
            services.AddScoped<IUserPreferencesRepository, UserPreferencesRepository>();
        }
    }
}
