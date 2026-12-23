using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MyGameCollection.Tests.Playwright.Fakes;

/// <summary>
/// Stands in for IGDB and ScanDex: answers the few kinds of requests the app sends them, from <see cref="FakeCatalog"/>.
/// </summary>
public sealed partial class FakeCatalogServer : IAsyncDisposable
{
    /// <summary>Searching for this makes IGDB fail.</summary>
    public const string FailingSearch = "make igdb fail";

    private readonly WebApplication _server;
    private readonly ConcurrentDictionary<string, SubmittedBarcode> _submittedBarcodes = new();

    public FakeCatalogServer()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        _server = builder.Build();

        _server.MapPost("/token", () => new { access_token = "test", expires_in = 5_000_000 });
        _server.MapPost("/igdb/{endpoint}", AnswerIgdbAsync);
        _server.MapGet("/scandex/lookup", FindBarcode);
        _server.MapPost("/scandex/create", SubmitBarcodeAsync);
    }

    public string TokenUrl => $"{BaseUrl}/token";
    public string IgdbUrl => $"{BaseUrl}/igdb/";
    public string ScanDexUrl => $"{BaseUrl}/scandex/";

    /// <summary>What users added to ScanDex, by barcode.</summary>
    public IReadOnlyDictionary<string, SubmittedBarcode> SubmittedBarcodes => _submittedBarcodes;

    private string BaseUrl => _server.Urls.Single();

    public Task StartAsync() => _server.StartAsync();

    public ValueTask DisposeAsync() => _server.DisposeAsync();

    /// <summary>Queries look like: search "mario"; fields name, cover.image_id; where id = 1; limit 12;</summary>
    private static async Task<IResult> AnswerIgdbAsync(string endpoint, HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        var query = await reader.ReadToEndAsync();

        var search = SearchClause().Match(query) is { Success: true } match ? match.Groups[1].Value : null;
        if (search == FailingSearch)
            return Results.StatusCode(StatusCodes.Status500InternalServerError);

        // The id in e.g. "where parent_game = 3", when the query has one.
        long? Id(string field) =>
            Regex.Match(query, $@"where {field} = \(?(\d+)") is { Success: true } where ? long.Parse(where.Groups[1].Value) : null;

        bool Found(string name) => search is not null && name.Contains(search, StringComparison.OrdinalIgnoreCase);

        return Results.Json(endpoint switch
        {
            "games" when Id("parent_game") is { } gameId => FakeCatalog.AddOns.Where(a => a.GameId == gameId).Select(a => a.Reply),
            "games" when Id("version_parent") is { } gameId => FakeCatalog.Editions.Where(e => e.GameId == gameId).Select(e => e.Reply),
            "games" when Id("id") is { } id => FakeCatalog.Games.Where(g => g.Id == id).Select(g => g.Reply),
            "games" when query.Contains("where game_type = ") => FakeCatalog.AddOns.Where(a => Found(a.Name)).Select(a => a.Reply),
            "games" => FakeCatalog.Games.Where(g => Found(g.Name)).Select(g => g.Reply),
            "game_time_to_beats" => FakeCatalog.Games.Where(g => g.Id == Id("game_id")).Select(g => g.TimeToBeat).OfType<object>(),
            "platforms" when Id("id") is { } id => FakeCatalog.Consoles.Where(c => c.Id == id).Select(c => c.Reply),
            "platforms" => FakeCatalog.Consoles.Where(c => Found(c.Name)).Select(c => c.Reply),
            "companies" => FakeCatalog.Companies.Where(c => c.Id == Id("id")).Select(c => c.Reply),
            _ => throw new InvalidOperationException($"The app asked IGDB for {endpoint}, which the tests don't know.")
        });
    }

    private static IResult FindBarcode(string value) => FakeCatalog.Barcodes.TryGetValue(value, out var reply)
        ? Results.Json(reply)
        : Results.NotFound(new { message = "Barcode not found" });

    private async Task<IResult> SubmitBarcodeAsync(HttpRequest request)
    {
        var form = await request.ReadFormAsync();
        var barcode = form["value"].ToString();
        if (barcode == FakeCatalog.RefusedBarcode)
            return Results.BadRequest(new { error = "This barcode is not allowed." });

        _submittedBarcodes[barcode] = new SubmittedBarcode(long.Parse(form["igdb_id"]!), long.Parse(form["platform_id"]!));
        return Results.Ok();
    }

    [GeneratedRegex("search \"([^\"]*)\"")]
    private static partial Regex SearchClause();
}

public sealed record SubmittedBarcode(long GameId, long PlatformId);
