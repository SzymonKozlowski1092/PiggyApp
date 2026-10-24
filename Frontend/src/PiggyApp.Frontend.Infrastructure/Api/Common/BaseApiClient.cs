using PiggyApp.Frontend.Contracts.Common.ApiResult;
using System.Net.Http.Json;
using System.Text.Json;

namespace PiggyApp.Frontend.Infrastructure.Api.Common;

internal abstract class BaseApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    protected BaseApiClient(HttpClient httpClient, bool propertyNameCaseInsensitive = true, TimeSpan? timeout = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _httpClient.Timeout = timeout ?? TimeSpan.FromSeconds(10);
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

    protected Task<ApiResult<TResponse>> SendAsync<TResponse>(
        HttpMethod httpMethod,
        string url,
        object? queryParams,
        CancellationToken ct = default)
        => SendAsync<TResponse, object?>(httpMethod, BuildUrl(url, queryParams), null, ct);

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

    private static string BuildUrl(string url, object? queryParams)
    {
        if (queryParams is null)
        {
            return url;
        }

        var query = queryParams
            .GetType()
            .GetProperties()
            .Select(property => new
            {
                Name = property.Name,
                Value = property.GetValue(queryParams)
            })
            .Where(param => param.Value is not null)
            .Select(param =>
                $"{Uri.EscapeDataString(param.Name)}={Uri.EscapeDataString(param.Value!.ToString()!)}");

        var queryString = string.Join("&", query);

        if (string.IsNullOrWhiteSpace(queryString))
        {
            return url;
        }

        var separator = url.Contains('?') ? '&' : '?';
        return $"{url}{separator}{queryString}";
    }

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
                return ApiResult<TResponse>.Failure(DeserializeError(content, (int)response.StatusCode));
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
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult<TResponse>.Failure(CreateTimeoutError());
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
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            return ApiResult<TResponse>.Failure(CreateUnexpectedClientError());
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
                return ApiResult.Failure(DeserializeError(content, (int)response.StatusCode));
            }

            return ApiResult.Success();
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult.Failure(CreateTimeoutError());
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
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            return ApiResult.Failure(CreateUnexpectedClientError());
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
            httpRequest.Content = request is HttpContent content
                ? content
                : JsonContent.Create(request, options: _jsonOptions);
        }

        return httpRequest;
    }

    private ApiError DeserializeError(string content, int status)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return ApiError.FromRaw("Serwer zwrócił błąd bez szczegółów.", status);
        }

        try
        {
            var error = JsonSerializer.Deserialize<ApiError>(content, _jsonOptions);
            return error is null
                ? ApiError.FromRaw("Serwer zwrócił nieczytelną odpowiedź błędu.", status)
                : error with { Status = status };
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            return ApiError.FromRaw("Nie udało się odczytać odpowiedzi błędu z serwera.", status);
        }
    }

    private static ApiError CreateTimeoutError()
        => ApiError.FromRaw(
            "Przekroczono czas oczekiwania na odpowiedź serwera. Spróbuj ponownie za chwilę.",
            408);

    private static ApiError CreateHttpRequestError(HttpRequestException ex)
        => new(
            Type: "http_request_error",
            Title: "Błąd połączenia",
            Status: 0,
            Detail: "Nie udało się połączyć z serwerem. Sprawdź połączenie internetowe i spróbuj ponownie.",
            Instance: string.Empty,
            Errors: null,
            TraceId: string.Empty,
            HttpMethod: string.Empty);

    private static ApiError CreateUnexpectedClientError()
        => ApiError.FromRaw("Wystąpił błąd podczas komunikacji z serwerem. Spróbuj ponownie za chwilę.");
}
