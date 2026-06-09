using PiggyApp.Frontend.Contracts.Common.ApiResult;
using System.Net.Http.Json;
using System.Text.Json;

namespace PiggyApp.Frontend.Infrastructure.Api.Common;

internal abstract class BaseApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    protected BaseApiClient(HttpClient httpClient, bool propertyNameCaseInsensitive = true)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = propertyNameCaseInsensitive
        };
    }

    protected Task<ApiResult<TResponse>> SendAsync<TResponse>(
        HttpMethod httpMethod,
        string url,
        CancellationToken ct = default)
        => SendAsync<TResponse, object?>(httpMethod, url, null, ct);

    protected Task<ApiResult<TResponse>> SendAsync<TResponse, TRequest>(
        HttpMethod httpMethod,
        string url,
        TRequest? request,
        CancellationToken ct = default)
        => SendWithResponseAsync<TResponse, TRequest>(httpMethod, url, request, ct);

    protected Task<ApiResult> SendAsync(
        HttpMethod httpMethod,
        string url,
        CancellationToken ct = default)
        => SendWithoutResponseAsync<object?>(httpMethod, url, null, ct);

    protected Task<ApiResult> SendAsync<TRequest>(
        HttpMethod httpMethod,
        string url,
        TRequest request,
        CancellationToken ct = default)
        => SendWithoutResponseAsync(httpMethod, url, request, ct);

    private async Task<ApiResult<TResponse>> SendWithResponseAsync<TResponse, TRequest>(
        HttpMethod httpMethod,
        string url,
        TRequest? request,
        CancellationToken ct)
    {
        try
        {
            using var httpRequest = CreateRequest(httpMethod, url, request);
            using var response = await _httpClient.SendAsync(httpRequest, ct);
            var content = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<TResponse>.Failure(DeserializeError(content));
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                return ApiResult<TResponse>.Failure(ApiError.FromRaw("Response data is null"));
            }

            var data = JsonSerializer.Deserialize<TResponse>(content, _jsonOptions);
            if (data is null)
            {
                return ApiResult<TResponse>.Failure(ApiError.FromRaw("Response data is null"));
            }

            return ApiResult<TResponse>.Success(data);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            return ApiResult<TResponse>.Failure(CreateHttpRequestError(ex));
        }
        catch (Exception ex)
        {
            return ApiResult<TResponse>.Failure(ApiError.FromRaw(ex.Message));
        }
    }

    private async Task<ApiResult> SendWithoutResponseAsync<TRequest>(
        HttpMethod httpMethod,
        string url,
        TRequest? request,
        CancellationToken ct)
    {
        try
        {
            using var httpRequest = CreateRequest(httpMethod, url, request);
            using var response = await _httpClient.SendAsync(httpRequest, ct);
            var content = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult.Failure(DeserializeError(content));
            }

            return ApiResult.Success();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            return ApiResult.Failure(CreateHttpRequestError(ex));
        }
        catch (Exception ex)
        {
            return ApiResult.Failure(ApiError.FromRaw(ex.Message));
        }
    }

    private HttpRequestMessage CreateRequest<TRequest>(
        HttpMethod httpMethod,
        string url,
        TRequest? request)
    {
        var httpRequest = new HttpRequestMessage(httpMethod, url);

        if (request is not null)
        {
            httpRequest.Content = JsonContent.Create(request, options: _jsonOptions);
        }

        return httpRequest;
    }

    private ApiError DeserializeError(string content)
        => JsonSerializer.Deserialize<ApiError>(content, _jsonOptions)
           ?? ApiError.FromRaw("Could not deserialize API error response.");

    private static ApiError CreateHttpRequestError(HttpRequestException ex)
        => new(
            Type: "http_request_error",
            Title: "HTTP request error",
            Status: 0,
            Detail: ex.Message,
            Instance: string.Empty,
            Errors: null,
            TraceId: string.Empty,
            HttpMethod: string.Empty);
}