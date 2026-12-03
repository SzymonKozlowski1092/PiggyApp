using System.Net;
using System.Text;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Auth.Dtos.Responses;
using PiggyApp.Frontend.Application.Extensions;
using PiggyApp.Frontend.Application.Threads.Queries.GetInviteCode;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;
using PiggyApp.Frontend.Infrastructure.Extensions;

internal static class ThreadInviteChecks
{
    public static async Task<int> RunAsync()
    {
        var passed = 0;
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException(name);
            Console.WriteLine($"PASS {name}");
            passed++;
        }

        var boundary = new InviteBoundary();
        var session = new InviteSession { UserId = boundary.UserId };
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ISecureStorageService>(session);
        services.AddApiClients(ContractApi.BaseUrl);
        services.AddApplication();
        services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => boundary));
        using var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();
        var popups = new InvitePopups();
        var viewModel = new ThreadSettingsViewModel(mediator, new InviteNavigation(), popups, session);
        var group = new ThreadNavigationParameter(boundary.ThreadId, "Testowy rachunek", false);

        var missing = await mediator.Send(new GetInviteCodeQuery(boundary.ThreadId));
        Check(!missing.IsSuccess && missing.Error?.Code == 404,
            "Invite lookup preserves HTTP 404 even when problem JSON omits the optional status field");
        boundary.InviteGetStatus = HttpStatusCode.Forbidden;
        var forbidden = await mediator.Send(new GetInviteCodeQuery(boundary.ThreadId));
        Check(!forbidden.IsSuccess && forbidden.Error?.Code == 403,
            "Permission failure preserves HTTP 403 when problem JSON omits status");
        var getsBeforeGenerating = boundary.InviteGets;

        await viewModel.Initialize(group);
        Check(viewModel.CanInvite && viewModel.ShowInviteCommand.CanExecute(null),
            "Group owner can generate an invitation using the account ID matched to ProfileId");
        await viewModel.ShowInviteCommand.ExecuteAsync(null);
        Check(viewModel.HasInviteCode && viewModel.InviteCode == "AB23CD45" &&
              boundary.InvitePosts == 1 && boundary.InviteGets == getsBeforeGenerating,
            "Group invitation uses the existing create-or-reuse endpoint without a prerequisite lookup");
        using (var body = JsonDocument.Parse(boundary.LastInviteBody!))
        {
            Check(body.RootElement.GetProperty("ThreadType").GetInt32() == 1 &&
                  body.RootElement.GetProperty("ThreadId").GetGuid() == boundary.ThreadId &&
                  body.RootElement.GetProperty("CurrencyCode").ValueKind == JsonValueKind.Null,
                "Group invitation sends the existing group contract with its thread ID");
        }

        boundary.MemberRole = 2;
        await viewModel.Initialize(group);
        Check(viewModel.CanInvite && !viewModel.HasInviteCode && viewModel.InviteCode == string.Empty,
            "Administrator can invite and reopening settings clears the previously displayed code");
        boundary.InvitePostStatus = HttpStatusCode.Forbidden;
        await viewModel.ShowInviteCommand.ExecuteAsync(null);
        Check(!viewModel.HasInviteCode && !viewModel.IsBusy && popups.Errors.Count == 1,
            "Server permission rejection does not display a code and releases the busy state");
        boundary.InvitePostStatus = HttpStatusCode.OK;
        await viewModel.ShowInviteCommand.ExecuteAsync(null);
        Check(viewModel.HasInviteCode && viewModel.InviteCode == "AB23CD45",
            "Invitation can be retried successfully after a server failure");

        boundary.MemberRole = 3;
        await viewModel.Initialize(group);
        var postsBeforeDenied = boundary.InvitePosts;
        await viewModel.ShowInviteCommand.ExecuteAsync(null);
        Check(!viewModel.CanInvite && !viewModel.ShowInviteCommand.CanExecute(null) &&
              boundary.InvitePosts == postsBeforeDenied,
            "Ordinary members cannot generate group invitations");

        boundary.MemberRole = 1;
        await viewModel.Initialize(group with { IsContact = true });
        await viewModel.ShowInviteCommand.ExecuteAsync(null);
        Check(!viewModel.CanInvite && boundary.InvitePosts == postsBeforeDenied,
            "Contact settings never create an invitation for an existing contact thread");

        session.UserId = null;
        boundary.MemberProfileId = null;
        await viewModel.Initialize(group);
        Check(!viewModel.CanInvite,
            "Missing session cannot match a placeholder member when checking invite permissions");

        session.UserId = boundary.UserId;
        boundary.MemberProfileId = boundary.UserId;
        await viewModel.Initialize(group);
        viewModel.IsBusy = true;
        Check(!viewModel.ShowInviteCommand.CanExecute(null),
            "Invite command is disabled while settings or a code are loading");
        viewModel.IsBusy = false;
        boundary.DetailsStatus = HttpStatusCode.Forbidden;
        await viewModel.RefreshCommand.ExecuteAsync(null);
        Check(viewModel.HasError && !viewModel.CanInvite && !viewModel.ShowInviteCommand.CanExecute(null),
            "Failed permission refresh does not retain a previous group's invite permission");

        return passed;
    }

    private sealed class InviteBoundary : HttpMessageHandler
    {
        public Guid ThreadId { get; } = Guid.Parse("992c6644-47a2-49b0-8ed4-9335027308fb");
        public Guid UserId { get; } = Guid.Parse("1e9871c6-f656-4e06-8ebc-18c3109d5eed");
        public Guid? MemberProfileId { get; set; } = Guid.Parse("1e9871c6-f656-4e06-8ebc-18c3109d5eed");
        public int MemberRole { get; set; } = 1;
        public HttpStatusCode DetailsStatus { get; set; } = HttpStatusCode.OK;
        public HttpStatusCode InvitePostStatus { get; set; } = HttpStatusCode.OK;
        public HttpStatusCode InviteGetStatus { get; set; } = HttpStatusCode.NotFound;
        public int InvitePosts { get; private set; }
        public int InviteGets { get; private set; }
        public string? LastInviteBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var path = request.RequestUri!.AbsolutePath;
            if (request.Method == HttpMethod.Get && path == $"/api/threads/{ThreadId}")
            {
                return DetailsStatus != HttpStatusCode.OK ? Problem(DetailsStatus) : Json(new ThreadDetailsResponseDto(
                    ThreadId, "Testowy rachunek", "PLN", new(1, "GROUP", "Group"), DateTimeOffset.UtcNow,
                    [new(Guid.Parse("b222887a-e7a1-4a13-a2ed-c5ef232df2f6"), "Użytkownik testowy", MemberProfileId,
                        new(MemberRole, "Role"), ThreadId)]));
            }
            if (request.Method == HttpMethod.Get && path == $"/api/threads/{ThreadId}/invite-codes")
            {
                InviteGets++;
                return Problem(InviteGetStatus);
            }
            if (request.Method == HttpMethod.Post && path == "/api/threads/invite-codes")
            {
                InvitePosts++;
                LastInviteBody = await request.Content!.ReadAsStringAsync(cancellationToken);
                return InvitePostStatus != HttpStatusCode.OK ? Problem(InvitePostStatus) : Json(new InviteCodeResponseDto(
                    Guid.Parse("35f65015-f474-4d12-bb9d-73d7f9de45ce"), "AB23CD45", ThreadId, UserId, null));
            }
            throw new InvalidOperationException($"Unexpected invite test request: {request.Method} {path}");
        }

        private static HttpResponseMessage Problem(HttpStatusCode status) => new(status)
        {
            Content = new StringContent("{\"detail\":\"Test API failure\"}", Encoding.UTF8, "application/problem+json")
        };
        private static HttpResponseMessage Json(object body) => new(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
    }

    private sealed class InviteSession : ISecureStorageService
    {
        public Guid? UserId { get; set; }
        public Task<Guid?> GetUserIdAsync() => Task.FromResult(UserId);
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>("invite-test-token");
        public Task SaveAuthSessionAsync(AuthResponse response) => Task.CompletedTask;
        public Task<Guid> GetOrCreateDeviceId() => Task.FromResult(Guid.Empty);
        public Task<Guid?> GetDeviceId() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<DateTimeOffset?> GetAccessTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<DateTimeOffset?> GetRefreshTokenExpiresAtAsync() => Task.FromResult<DateTimeOffset?>(null);
        public Task<Guid?> GetSessionIdAsync() => Task.FromResult<Guid?>(null);
        public Task ClearAuthSessionAsync() => Task.CompletedTask;
    }

    private sealed class InviteNavigation : INavigationService
    {
        public Task GoToAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter) where TViewModel : class => Task.CompletedTask;
        public Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class => Task.CompletedTask;
        public Task GoBackAsync() => Task.CompletedTask;
    }

    private sealed class InvitePopups : IPopupService
    {
        public List<string> Errors { get; } = [];
        public Task<TResult?> ShowAsync<TPopupViewModel, TParameter, TResult>(TParameter parameter) where TPopupViewModel : class => Task.FromResult(default(TResult));
        public Task ShowInfoAsync(string title, string message, string buttonText = "OK") => Task.CompletedTask;
        public Task ShowErrorAsync(string title, string message, string buttonText = "OK") { Errors.Add(message); return Task.CompletedTask; }
        public Task<bool> ShowConfirmAsync(string title, string message, string accept = "OK", string cancel = "Anuluj") => Task.FromResult(false);
    }
}
