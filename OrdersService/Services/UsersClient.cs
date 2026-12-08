using System.Net;
using System.Text.Json;
using OrdersService.Exceptions;
using OrdersService.Models;

namespace OrdersService.Services;

/// <summary>
/// Calls UsersService. Returns null when the user does not exist; every transport or
/// protocol failure is wrapped in DownstreamServiceException (mapped to HTTP 502).
/// </summary>
public class UsersClient : IUsersClient
{
    private const string Service = "UsersService";
    private readonly HttpClient _http;

    public UsersClient(HttpClient http) => _http = http;

    // Inter-service call #1: REST
    public Task<UserDto?> GetUserViaRestAsync(int id) => CallAsync(async () =>
    {
        using var response = await _http.GetAsync($"/users/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        if (!response.IsSuccessStatusCode)
            throw new DownstreamServiceException(Service, $"returned HTTP {(int)response.StatusCode}");
        return await response.Content.ReadFromJsonAsync<UserDto>();
    });

    // Inter-service call #2: GraphQL (the caller chooses the fields it needs)
    public Task<UserDto?> GetUserViaGraphQLAsync(int id) => CallAsync(async () =>
    {
        using var response = await _http.PostAsJsonAsync("/graphql", new
        {
            query = "query($id: Int!){ user(id:$id){ id name } }",
            variables = new { id }
        });
        if (!response.IsSuccessStatusCode)
            throw new DownstreamServiceException(Service, $"GraphQL endpoint returned HTTP {(int)response.StatusCode}");

        var doc = await response.Content.ReadFromJsonAsync<JsonElement>();

        // GraphQL reports failures inside a 200 response, so check the errors array explicitly
        if (doc.TryGetProperty("errors", out var errors) && errors.GetArrayLength() > 0)
            throw new DownstreamServiceException(Service,
                $"GraphQL error: {errors[0].GetProperty("message").GetString()}");

        var user = doc.GetProperty("data").GetProperty("user");
        return user.ValueKind == JsonValueKind.Null
            ? null
            : user.Deserialize<UserDto>(JsonSerializerOptions.Web);
    });

    /// <summary>Wraps low-level failures so callers only deal with one exception type.</summary>
    private static async Task<UserDto?> CallAsync(Func<Task<UserDto?>> call)
    {
        try
        {
            return await call();
        }
        catch (HttpRequestException ex)
        {
            throw new DownstreamServiceException(Service, "is unreachable", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new DownstreamServiceException(Service, "timed out", ex);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new DownstreamServiceException(Service, "returned an unexpected response", ex);
        }
    }
}
