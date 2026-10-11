using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Threads.API.Grpc.GrpcServices;
using PiggyApp.Threads.Application.Abstractions.Services.Policies;
using PiggyApp.Threads.Application.Extensions;
using PiggyApp.Threads.Domain.Constants;
using PiggyApp.Threads.Domain.Entities;
using PiggyApp.Threads.Domain.Repositories;
using PiggyApp.Threads.Infrastructure.Persistance;
using PiggyApp.Threads.Infrastructure.Repositories;
using PiggyApp.Threads.Infrastructure.Services.Policies;
using ThreadsService.Grpc.Services;
using Xunit;
using DomainThread = PiggyApp.Threads.Domain.Entities.Thread;

namespace PiggyApp.Threads.Integration.Tests;

public sealed class ThreadMembersGrpcServiceTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExistingMember_InFreshContext_ReturnsMemberWithRole(bool contact)
    {
        var profileId = Guid.NewGuid();
        var thread = CreateThread(contact, profileId);
        var expectedMember = Assert.Single(thread.Members, member => member.ProfileId == profileId);
        await using var provider = CreateProvider(profileId);

        await using (var seedScope = provider.CreateAsyncScope())
        {
            var dbContext = seedScope.ServiceProvider.GetRequiredService<ThreadsDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
            dbContext.Threads.Add(thread);
            await dbContext.SaveChangesAsync();
        }

        // A new request scope prevents tracked seed entities from filling the Members navigation.
        await using var requestScope = provider.CreateAsyncScope();
        var requestContext = requestScope.ServiceProvider.GetRequiredService<ThreadsDbContext>();
        Assert.Empty(requestContext.ChangeTracker.Entries());
        var service = new ThreadMembersGrpcService(
            requestScope.ServiceProvider.GetRequiredService<IMediator>());

        var response = await service.GetThreadMember(new GetThreadMemberRequest
        {
            ThreadId = thread.Id.ToString(),
            ProfileId = profileId.ToString()
        }, null!);

        Assert.Equal(expectedMember.Id.ToString(), response.Id);
        Assert.Equal(thread.Id.ToString(), response.ThreadId);
        Assert.Equal(profileId.ToString(), response.ProfileId);
        Assert.Equal("Existing member", response.DisplayName);
        Assert.NotNull(response.Role);
        Assert.Equal(expectedMember.RoleId, response.Role.Id);
        Assert.Equal(contact ? ThreadMemberRoleConstants.OwnerName : ThreadMemberRoleConstants.MemberName,
            response.Role.Name);
    }

    private static DomainThread CreateThread(bool contact, Guid profileId)
    {
        var creatorProfileId = Guid.NewGuid();
        if (contact)
        {
            var result = ContactThread.CreateWithUserMember(
                "Creator", creatorProfileId, "Existing member", profileId, "PLN");
            Assert.True(result.IsSuccess);
            return result.Value!;
        }

        var groupResult = GroupThread.Create(creatorProfileId, "Creator", "Group", "PLN");
        Assert.True(groupResult.IsSuccess);
        var group = groupResult.Value!;
        var addMemberResult = group.AddMember("Existing member", ThreadMemberRoleConstants.MemberId, profileId);
        Assert.True(addMemberResult.IsSuccess);
        return group;
    }

    private static ServiceProvider CreateProvider(Guid profileId)
    {
        var services = new ServiceCollection();
        var databaseName = Guid.NewGuid().ToString();
        services.AddLogging();
        services.AddApplication();
        services.AddDbContext<ThreadsDbContext>(options => options.UseInMemoryDatabase(databaseName));
        services.AddScoped<IThreadRepository, ThreadRepository>();
        services.AddScoped<IThreadAuthorizationService, ThreadAuthorizationService>();
        services.AddSingleton<IUserContext>(new AuthenticatedUserContext(profileId));
        return services.BuildServiceProvider();
    }

    private sealed class AuthenticatedUserContext(Guid profileId) : IUserContext
    {
        public Guid? UserId => profileId;
        public bool IsAuthenticated => true;
        public string Email => "member@example.com";
        public string? AccessToken => "test-token";
    }
}
