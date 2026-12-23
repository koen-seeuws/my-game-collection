using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyGameCollection.Application.Abstractions.Services;
using MyGameCollection.Application.Abstractions.Services.Barcodes;

namespace MyGameCollection.Infrastructure.ScanDex;

/// <summary>Looks up which IGDB game a barcode belongs to on ScanDex, and adds the matches it doesn't know yet.</summary>
internal sealed class ScanDexBarcodeCatalogService(HttpClient httpClient, IOptions<ScanDexOptions> options,
    ILogger<ScanDexBarcodeCatalogService> logger) : IBarcodeCatalogService
{
    public async Task<BarcodeMatchDto?> FindAsync(Barcode barcode, CancellationToken cancellationToken = default)
    {
        var settings = EnsureConfigured("look up barcodes");

        using var request = new HttpRequestMessage(HttpMethod.Get,
            new Uri(settings.ApiBaseUrl, $"lookup?value={Uri.EscapeDataString(barcode.Value)}"));

        var match = await SendAsync(request, "look up the barcode", async response =>
        {
            // ScanDex answers 404 for a barcode it has never seen.
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            await EnsureSuccessAsync(response, "look up the barcode", cancellationToken);
            var lookup = await response.Content.ReadFromJsonAsync<ScanDexLookup>(cancellationToken);
            return lookup is null ? null : ToMatch(lookup);
        }, cancellationToken);

        if (match is null)
            logger.LogInformation("ScanDex does not know which game barcode {Barcode} is.", barcode);
        else
            logger.LogDebug("ScanDex knows barcode {Barcode} as IGDB game {CatalogGameId}.", barcode, match.CatalogGameId);

        return match;
    }

    public async Task SubmitAsync(NewBarcodeMatchDto match, CancellationToken cancellationToken = default)
    {
        var settings = EnsureConfigured("add barcodes");

        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(settings.ApiBaseUrl, "create"))
        {
            // ScanDex reads /create's parameters from a form body only: it ignores a JSON one.
            Content = new FormUrlEncodedContent(ToCreateForm(match))
        };

        await SendAsync<object?>(request, "add the barcode", async response =>
        {
            await EnsureSuccessAsync(response, "add the barcode", cancellationToken);
            return null;
        }, cancellationToken);

        logger.LogInformation("Added barcode {Barcode} to ScanDex as IGDB game {CatalogGameId} on platform {CatalogPlatformId}.",
            match.Barcode, match.CatalogGameId, match.CatalogPlatformId);
    }

    private ScanDexOptions EnsureConfigured(string action)
    {
        var settings = options.Value;
        if (!settings.IsConfigured)
            throw new CatalogUnavailableException(
                $"Barcode lookup is not set up yet. Configure ScanDex:AccessToken to {action}.");
        return settings;
    }

    /// <summary>Sends an authorized request to ScanDex, reporting it being unreachable or slow as unavailable.</summary>
    private async Task<T> SendAsync<T>(HttpRequestMessage request, string action,
        Func<HttpResponseMessage, Task<T>> read, CancellationToken cancellationToken)
    {
        request.Headers.TryAddWithoutValidation("Authorization", options.Value.AccessToken);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            return await read(response);
        }
        catch (HttpRequestException ex)
        {
            throw new CatalogUnavailableException("ScanDex could not be reached. Try again later.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new CatalogUnavailableException($"ScanDex took too long to {action}. Try again later.", ex);
        }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, string action, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new CatalogUnavailableException("ScanDex refused the access token. Check ScanDex:AccessToken.");

        if (response.StatusCode == HttpStatusCode.TooManyRequests)
            throw new CatalogUnavailableException("ScanDex is receiving too many requests right now. Try again in a moment.");

        // ScanDex explains a refusal (e.g. a missing parameter) in an "error".
        var reason = await ReadMessageAsync(response, cancellationToken);
        throw new CatalogUnavailableException(reason is null
            ? $"ScanDex could not {action} (HTTP {(int)response.StatusCode})."
            : $"ScanDex could not {action}: {reason}");
    }

    private static async Task<string?> ReadMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ScanDexError>(cancellationToken);
            var reason = error?.Error ?? error?.Message;
            return string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or NotSupportedException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>The game a barcode is matched to; empty while ScanDex knows the barcode but not its game.</summary>
    internal static BarcodeMatchDto? ToMatch(ScanDexLookup lookup)
    {
        if (lookup.IgdbMetadata is not { Id: { } gameId } metadata)
            return null;

        return new BarcodeMatchDto
        {
            CatalogGameId = gameId,
            GameName = string.IsNullOrWhiteSpace(metadata.Name) ? $"IGDB game {gameId}" : metadata.Name.Trim(),
            CatalogPlatformId = metadata.Platform?.Id ?? metadata.PlatformId,
            PlatformName = string.IsNullOrWhiteSpace(metadata.Platform?.Name) ? null : metadata.Platform.Name.Trim()
        };
    }

    /// <summary>The form fields of ScanDex's /create.</summary>
    internal static IEnumerable<KeyValuePair<string, string>> ToCreateForm(NewBarcodeMatchDto match) =>
    [
        new("igdb_id", match.CatalogGameId.ToString(CultureInfo.InvariantCulture)),
        new("platform_id", match.CatalogPlatformId.ToString(CultureInfo.InvariantCulture)),
        new("platform", match.PlatformName),
        new("name", match.GameName),
        // The digits as printed: ScanDex checks their count, so leading zeros must stay.
        new("value", match.Barcode.Value)
    ];
}
