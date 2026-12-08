using System.Net;
using System.Text.Json;
using GraphQL_POC.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace GraphQL_POC.Services;

public static class HttpClientExtensions
{
    /// <summary>GET a REST resource; returns default (null) on 404, throws DownstreamServiceException on failure.</summary>
    public static Task<T?> GetOrNullAsync<T>(this HttpClient client, string url, string service) =>
        RunAsync(service, async () =>
        {
            using var response = await client.GetAsync(url);
            if (response.StatusCode == HttpStatusCode.NotFound) return default;
            await response.ThrowIfFailedAsync(service);
            return await response.Content.ReadFromJsonAsync<T>();
        });

    /// <summary>
    /// Maps a failed response to an exception: 400 → RequestRejectedException with the
    /// service's error code and message; anything else → DownstreamServiceException.
    /// </summary>
    public static async Task ThrowIfFailedAsync(this HttpResponseMessage response, string service)
    {
        if (response.IsSuccessStatusCode) return;

        var problem = await TryReadProblemAsync(response);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var code = problem?.Extensions.TryGetValue("code", out var c) == true ? c?.ToString() : null;
            var message = problem?.Detail
                          ?? (problem?.Errors.Count > 0
                              ? string.Join("; ", problem.Errors.SelectMany(e => e.Value))
                              : problem?.Title)
                          ?? $"{service} rejected the request";
            throw new RequestRejectedException(code ?? "BAD_REQUEST", message);
        }

        var reason = problem?.Detail is { } d ? $": {d}" : string.Empty;
        throw new DownstreamServiceException(service, $"returned HTTP {(int)response.StatusCode}{reason}");
    }

    /// <summary>Wraps transport failures so resolvers only see this POC's exception types.</summary>
    public static async Task<T> RunAsync<T>(string service, Func<Task<T>> call)
    {
        try
        {
            return await call();
        }
        catch (HttpRequestException ex)
        {
            throw new DownstreamServiceException(service, "is unreachable", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new DownstreamServiceException(service, "timed out", ex);
        }
        catch (JsonException ex)
        {
            throw new DownstreamServiceException(service, "returned an unexpected response", ex);
        }
    }

    private static async Task<ValidationProblemDetails?> TryReadProblemAsync(HttpResponseMessage response)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        }
        catch (Exception)
        {
            return null; // body was not ProblemDetails JSON
        }
    }
}
