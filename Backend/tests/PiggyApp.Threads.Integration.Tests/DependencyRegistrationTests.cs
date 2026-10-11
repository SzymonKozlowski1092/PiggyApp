using System.Security.Cryptography;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Backend.Integrations.UserProfileService.Abstractions.Services;
using PiggyApp.Backend.Shared.Application.Results;
using PiggyApp.Backend.Shared.Infrastructure.Extensions;
using PiggyApp.Threads.API.Extensions;
using PiggyApp.Threads.Application.Extensions;
using PiggyApp.Threads.Application.InviteCodes.UseInviteCode;
using PiggyApp.Threads.Application.Threads.Commands.Contact.CreatePlaceholderContact;
using PiggyApp.Threads.Application.Threads.Commands.Contact.CreateUserContact;
using PiggyApp.Threads.Application.Threads.Commands.Group.CreateGroup;
using PiggyApp.Threads.Application.Threads.Dtos;
using PiggyApp.Threads.Infrastructure.Extensions;
using Xunit;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class DependencyRegistrationTests
{
    [Fact]
    public async Task ProductionRegistrations_ValidateAndResolveProfileDependentHandlers()
    {
        using var rsa = RSA.Create(2048);
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(API.Program).Assembly.FullName,
            Args = []
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:PublicKeyPem"] = rsa.ExportSubjectPublicKeyInfoPem(),
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
            ["ConnectionStrings:piggyapp-threads"] = "Server=localhost;Database=threads-test;User Id=test;Password=test;TrustServerCertificate=True"
        });
        builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateOnBuild = true;
            options.ValidateScopes = true;
        });
        builder.AddServiceDefaults();
        builder.AddPresentation();
        builder.Services.AddApplication();
        builder.AddInfrastructure();
        builder.Services.AddSharedInfrastructure();

        await using var app = builder.Build();
        using var scope = app.Services.CreateScope();

        ResolveThreadHandler<CreateGroupCommand>(scope.ServiceProvider);
        ResolveThreadHandler<CreateUserContactCommand>(scope.ServiceProvider);
        ResolveThreadHandler<CreatePlaceholderContactCommand>(scope.ServiceProvider);

        // This handler constructs both group and contact invite-code usage strategies.
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<
            IRequestHandler<UseInviteCodeCommand, ApplicationResult>>());

        var profileService = scope.ServiceProvider.GetRequiredService<IProfileService>();
        Assert.Same(profileService, scope.ServiceProvider.GetRequiredService<IProfileService>());
        using var otherScope = app.Services.CreateScope();
        Assert.NotSame(profileService, otherScope.ServiceProvider.GetRequiredService<IProfileService>());
    }

    private static void ResolveThreadHandler<TRequest>(IServiceProvider services)
        where TRequest : IRequest<ApplicationResult<ThreadDetailsResponseDto>> =>
        Assert.NotNull(services.GetRequiredService<
            IRequestHandler<TRequest, ApplicationResult<ThreadDetailsResponseDto>>>());
}
