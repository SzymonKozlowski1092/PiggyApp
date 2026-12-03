using System.Security.Cryptography;
using System.Reflection;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Shared.Abstractions.Communication.IdentityService.Services;
using PiggyApp.Shared.Abstractions.Communication.ThreadsService.Services;
using PiggyApp.Shared.Abstractions.Communication.UserProfileService.Services;
using PiggyApp.Shared.Abstractions.Services.Currencies.Services;
using PiggyApp.Shared.Utils.Application.Results;
using PiggyApp.Shared.Utils.Application.Results.Errors;
using PiggyApp.Threads.Application.InviteCodes.UseInviteCode;
using PiggyApp.Threads.Application.Threads.Commands.Contact.CreatePlaceholderContact;
using PiggyApp.Threads.Application.Threads.Commands.Contact.CreateUserContact;
using PiggyApp.Threads.Application.Threads.Commands.Group.CreateGroup;
using PiggyApp.Threads.Application.Threads.Dtos;
using Xunit;
using BackendProgram = PiggyApp.Backend.Program;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class DependencyRegistrationTests
{
    [Theory]
    [InlineData("Identity", "API")]
    [InlineData("UserProfile", "API")]
    [InlineData("Threads", "API")]
    [InlineData("Expenses", "Api")]
    public void ModulesReferenceOtherModulesThroughSharedContracts(string module, string apiLayer)
    {
        string[] modules = ["Identity", "UserProfile", "Threads", "Expenses"];
        foreach (var layer in new[] { apiLayer, "Application", "Domain", "Infrastructure" })
        {
            var assembly = Assembly.Load($"PiggyApp.{module}.{layer}");
            var otherModules = modules.Where(name => name != module);
            Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
                otherModules.Any(name => reference.Name!.StartsWith($"PiggyApp.{name}.", StringComparison.Ordinal)));
        }
    }

    [Fact]
    public async Task ProductionRegistrations_ValidateAndResolveProfileDependentHandlers()
    {
        using var rsa = RSA.Create(2048);
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(BackendProgram).Assembly.FullName,
            Args = []
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:PublicKeyPem"] = rsa.ExportSubjectPublicKeyInfoPem(),
            ["Jwt:PrivateKeyPem"] = rsa.ExportPkcs8PrivateKeyPem(),
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
            ["ConnectionStrings:PiggyApp"] = "Server=localhost;Database=piggyapp-test;User Id=test;Password=test;TrustServerCertificate=True"
        });
        builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateOnBuild = true;
            options.ValidateScopes = true;
        });
        BackendProgram.ConfigureServices(builder);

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
        var threadClient = scope.ServiceProvider.GetRequiredService<IThreadClient>();
        Assert.Same(threadClient, scope.ServiceProvider.GetRequiredService<IThreadMemberClient>());
        using var otherScope = app.Services.CreateScope();
        Assert.NotSame(profileService, otherScope.ServiceProvider.GetRequiredService<IProfileService>());
        Assert.NotSame(threadClient, otherScope.ServiceProvider.GetRequiredService<IThreadClient>());

        var usersService = scope.ServiceProvider.GetRequiredService<IUsersService>();
        var currencyCatalog = scope.ServiceProvider.GetRequiredService<ICurrencyCatalog>();
        var userId = Guid.NewGuid();
        Assert.IsType<Unauthorized>((await usersService.IsUserExistAsync(userId)).Error);
        Assert.IsType<Unauthorized>((await profileService.GetProfileByUserIdAsync(userId)).Error);
        Assert.IsType<Unauthorized>((await currencyCatalog.GetByCodesAsync(["PLN"])).Error);
    }

    private static void ResolveThreadHandler<TRequest>(IServiceProvider services)
        where TRequest : IRequest<ApplicationResult<ThreadDetailsResponseDto>> =>
        Assert.NotNull(services.GetRequiredService<
            IRequestHandler<TRequest, ApplicationResult<ThreadDetailsResponseDto>>>());
}
