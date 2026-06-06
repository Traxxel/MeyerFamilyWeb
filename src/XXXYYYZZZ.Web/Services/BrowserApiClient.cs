using System.Text.Json;
using XXXYYYZZZ.Web.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace XXXYYYZZZ.Web.Services;

public sealed class BrowserApiClient(IJSRuntime jsRuntime, IOptions<ApiOptions> apiOptions)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly string _baseUrl = apiOptions.Value.BaseUrl.TrimEnd('/');

    public async Task<T> GetAsync<T>(string path)
    {
        var response = await SendAsync("GET", path);
        return Deserialize<T>(response.Text);
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest request)
    {
        var response = await SendAsync("POST", path, request);
        return Deserialize<TResponse>(response.Text);
    }

    public async Task PostAsync<TRequest>(string path, TRequest request)
    {
        await SendAsync("POST", path, request);
    }

    public async Task<TResponse> PutAsync<TRequest, TResponse>(string path, TRequest request)
    {
        var response = await SendAsync("PUT", path, request);
        return Deserialize<TResponse>(response.Text);
    }

    public async Task DeleteAsync(string path)
    {
        await SendAsync("DELETE", path);
    }

    public Task LoginAsync(string userNameOrEmail, string password) =>
        SendAsync("POST", "/api/auth/login", new { userNameOrEmail, password });

    public Task LogoutAsync() => SendAsync("POST", "/api/auth/logout", null);

    private async Task<BrowserApiResponse> SendAsync(string method, string path, object? body = null)
    {
        var targetUrl = path.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? path
            : $"{_baseUrl}{path}";

        var response = await jsRuntime.InvokeAsync<BrowserApiResponse>("xxxyyyzzzApi.send", targetUrl, method, body);
        if (!response.Ok)
        {
            throw CreateException(response);
        }

        return response;
    }

    private static ApiRequestException CreateException(BrowserApiResponse response)
    {
        if (string.IsNullOrWhiteSpace(response.Text))
        {
            return new ApiRequestException("Die Anfrage an die API ist fehlgeschlagen.", response.Status, response.ErrorCode);
        }

        try
        {
            using var document = JsonDocument.Parse(response.Text);
            var root = document.RootElement;

            if (root.TryGetProperty("errors", out var errorsNode) && errorsNode.ValueKind == JsonValueKind.Object)
            {
                var errors = errorsNode.EnumerateObject()
                    .SelectMany(property => property.Value.EnumerateArray().Select(item => item.GetString() ?? string.Empty))
                    .Where(message => !string.IsNullOrWhiteSpace(message))
                    .ToArray();

                var title = root.TryGetProperty("title", out var titleNode) ? titleNode.GetString() : null;
                return new ApiRequestException(title ?? "Validierung fehlgeschlagen.", response.Status, response.ErrorCode, errors);
            }

            var detail = root.TryGetProperty("detail", out var detailNode) ? detailNode.GetString() : null;
            var errorCode = root.TryGetProperty("errorCode", out var errorCodeNode) ? errorCodeNode.GetString() ?? response.ErrorCode : response.ErrorCode;
            return new ApiRequestException(detail ?? "Die Anfrage an die API ist fehlgeschlagen.", response.Status, errorCode);
        }
        catch (JsonException)
        {
            return new ApiRequestException(response.Text, response.Status, response.ErrorCode);
        }
    }

    private static T Deserialize<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Activator.CreateInstance<T>();
        }

        return JsonSerializer.Deserialize<T>(json, JsonOptions)
            ?? throw new InvalidOperationException("Die API-Antwort konnte nicht gelesen werden.");
    }
}
