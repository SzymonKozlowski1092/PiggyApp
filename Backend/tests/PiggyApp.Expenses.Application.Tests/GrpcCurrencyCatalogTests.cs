using Grpc.Core;
using Microsoft.Extensions.Logging.Abstractions;
using PiggyApp.Backend.Shared.Application.Abstractions.Auth;
using PiggyApp.Expenses.Infrastructure.Services.GrpcClients;
using UserProfile.Currencies.Grpc;

namespace PiggyApp.Expenses.Application.Tests;

public sealed class GrpcCurrencyCatalogTests
{
    [Fact]
    public async Task GetByCodesAsync_sends_authenticated_bounded_request_and_preserves_catalog_precision()
    {
        using var cancellation = new CancellationTokenSource();
        var response = new GetCurrenciesResponse();
        response.Currencies.Add(new CurrencyResponse { Code = "KWD", Name = "Kuwaiti dinar", Symbol = "KD", Precision = 3 });
        response.Currencies.Add(new CurrencyResponse { Code = "CLF", Name = "Unidad de Fomento", Symbol = "UF", Precision = 4 });
        var invoker = new CatalogCallInvoker((_, _) => Task.FromResult(response));
        var catalog = CreateCatalog(invoker);
        var beforeRequest = DateTime.UtcNow;

        var result = await catalog.GetByCodesAsync(["KWD", "CLF"], cancellation.Token);

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Collection(result.Data!,
            currency => { Assert.Equal("KWD", currency.Code); Assert.Equal(3, currency.Precision); },
            currency => { Assert.Equal("CLF", currency.Code); Assert.Equal(4, currency.Precision); });
        Assert.Equal(new[] { "KWD", "CLF" }, invoker.Request!.Codes);
        Assert.Equal("Bearer catalog-access-token",
            Assert.Single(invoker.Options.Headers!, entry => entry.Key == "authorization").Value);
        Assert.Equal(cancellation.Token, invoker.Options.CancellationToken);
        Assert.NotNull(invoker.Options.Deadline);
        Assert.InRange(invoker.Options.Deadline.Value, beforeRequest, DateTime.UtcNow.AddMinutes(1));
        Assert.Equal("GetCurrencies", invoker.MethodName);
    }

    [Theory]
    [InlineData(StatusCode.NotFound, 404)]
    [InlineData(StatusCode.Unauthenticated, 401)]
    [InlineData(StatusCode.Unavailable, 500)]
    [InlineData(StatusCode.Cancelled, 500)]
    public async Task GetByCodesAsync_maps_rpc_failures_without_fabricating_currency_metadata(StatusCode code, int expectedStatus)
    {
        var invoker = new CatalogCallInvoker((_, _) =>
            Task.FromException<GetCurrenciesResponse>(new RpcException(new Status(code, "Catalog rejected the request."))));
        var catalog = CreateCatalog(invoker);

        var result = await catalog.GetByCodesAsync(["PLN"]);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedStatus, result.Error!.Status);
        Assert.Equal("Catalog rejected the request.", result.Error.Message);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task GetByCodesAsync_propagates_caller_cancellation_instead_of_returning_server_error()
    {
        using var cancellation = new CancellationTokenSource();
        var invoker = new CatalogCallInvoker((_, options) =>
        {
            Assert.Equal(cancellation.Token, options.CancellationToken);
            cancellation.Cancel();
            return Task.FromException<GetCurrenciesResponse>(
                new RpcException(new Status(StatusCode.Cancelled, "Caller cancelled.")));
        });
        var catalog = CreateCatalog(invoker);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => catalog.GetByCodesAsync(["PLN"], cancellation.Token));
    }

    private static GrpcCurrencyCatalog CreateCatalog(CatalogCallInvoker invoker) =>
        new(new CurrenciesGrpc.CurrenciesGrpcClient(invoker), new TestUserContext(), NullLogger<GrpcCurrencyCatalog>.Instance);

    private sealed class TestUserContext : IUserContext
    {
        public Guid? UserId { get; } = Guid.Parse("00000000-0000-0000-0000-000000000001");
        public bool IsAuthenticated => true;
        public string Email => "catalog@example.test";
        public string? AccessToken => "catalog-access-token";
    }

    private sealed class CatalogCallInvoker(Func<GetCurrenciesRequest, CallOptions, Task<GetCurrenciesResponse>> respond) : CallInvoker
    {
        public GetCurrenciesRequest? Request { get; private set; }
        public CallOptions Options { get; private set; }
        public string? MethodName { get; private set; }

        public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
            Method<TRequest, TResponse> method, string? host, CallOptions options, TRequest request)
        {
            Request = Assert.IsType<GetCurrenciesRequest>(request);
            Options = options;
            MethodName = method.Name;
            return new AsyncUnaryCall<TResponse>(
                RespondAsync<TResponse>(Request, options), Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess, () => new Metadata(), () => { });
        }

        private async Task<TResponse> RespondAsync<TResponse>(GetCurrenciesRequest request, CallOptions options) =>
            (TResponse)(object)await respond(request, options);

        public override TResponse BlockingUnaryCall<TRequest, TResponse>(
            Method<TRequest, TResponse> method, string? host, CallOptions options, TRequest request) =>
            throw new NotSupportedException();

        public override AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
            Method<TRequest, TResponse> method, string? host, CallOptions options, TRequest request) =>
            throw new NotSupportedException();

        public override AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
            Method<TRequest, TResponse> method, string? host, CallOptions options) =>
            throw new NotSupportedException();

        public override AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
            Method<TRequest, TResponse> method, string? host, CallOptions options) =>
            throw new NotSupportedException();
    }
}
