using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGameCollection.Application.Abstractions.Services;

namespace MyGameCollection.Infrastructure.IGDB;

/// <summary>Sends Apicalypse queries to the IGDB API.</summary>
internal sealed class IgdbClient(HttpClient httpClient, IgdbTokenProvider tokenProvider, IOptions<IgdbOptions> options,
    ILogger<IgdbClient> logger)
{
    public const string ImageBaseUrl = "https://images.igdb.com/igdb/image/upload";

    /// <summary>Enough for IGDB's explanation, but not for a whole error page.</summary>
    private const int MaxLoggedReply = 500;

    public async Task<IReadOnlyList<T>> QueryAsync<T>(string endpoint, string apicalypse, CancellationToken ct)
    {
        var settings = options.Value;
        if (!settings.IsConfigured)
            throw new CatalogUnavailableException(
                "IGDB lookup is not set up yet. Configure Igdb:ClientId and Igdb:ClientSecret to search the catalog.");

        try
        {
            using var response = await SendAsync(endpoint, apicalypse, forceNewToken: false, ct);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                // The cached token was revoked or expired early: get a new one and retry once.
                logger.LogInformation("IGDB no longer accepts the access token: getting a new one.");
                using var retry = await SendAsync(endpoint, apicalypse, forceNewToken: true, ct);
                return await ReadAsync<T>(endpoint, retry, ct);
            }

            return await ReadAsync<T>(endpoint, response, ct);
        }
        catch (HttpRequestException ex)
        {
            // Logged here, as not every caller lets the exception through.
            logger.LogWarning("IGDB could not be reached for {Endpoint}: {Reason}", endpoint, ex.Message);
            throw new CatalogUnavailableException("IGDB could not be reached. Try again later.", ex);
        }
    }

    /// <summary>Quotes a value for use in an Apicalypse string literal.</summary>
    public static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    public static string? ImageUrl(string? imageId, string size) =>
        string.IsNullOrEmpty(imageId) ? null : $"{ImageBaseUrl}/{size}/{imageId}.png";

    private async Task<HttpResponseMessage> SendAsync(string endpoint, string apicalypse, bool forceNewToken, CancellationToken ct)
    {
        var token = await tokenProvider.GetTokenAsync(forceNewToken, ct);

        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(options.Value.ApiBaseUrl, endpoint))
        {
            Content = new StringContent(apicalypse, Encoding.UTF8, "text/plain")
        };
        request.Headers.Add("Client-ID", options.Value.ClientId);
        request.Headers.Authorization = new("Bearer", token);

        return await httpClient.SendAsync(request, ct);
    }

    private async Task<IReadOnlyList<T>> ReadAsync<T>(string endpoint, HttpResponseMessage response, CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode)
        {
            // IGDB explains what is wrong with a query in the body.
            var reply = await response.Content.ReadAsStringAsync(ct);
            logger.LogWarning("IGDB replied {StatusCode} to a query for {Endpoint}: {Reply}",
                (int)response.StatusCode, endpoint, reply.Length > MaxLoggedReply ? reply[..MaxLoggedReply] + "..." : reply);
        }

        if (response.StatusCode == HttpStatusCode.TooManyRequests)
            throw new CatalogUnavailableException("IGDB is receiving too many requests right now. Try again in a moment.");

        if (!response.IsSuccessStatusCode)
            throw new CatalogUnavailableException($"IGDB could not handle the search (HTTP {(int)response.StatusCode}).");

        var results = await response.Content.ReadFromJsonAsync<List<T>>(ct) ?? [];
        logger.LogDebug("IGDB replied with {ResultCount} {Endpoint}.", results.Count, endpoint);
        return results;
    }
}
