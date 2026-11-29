using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGame;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;
using MyGameCollection.Application.Abstractions.Queries.GetGameCatalogDetails;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;
using MyGameCollection.Presentation.Contracts.Catalog;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The external catalog (IGDB) of games, add-ons and consoles, used to prefill the forms.</summary>
/// <remarks>Replies 503 Service Unavailable when IGDB is not configured or could not be reached.</remarks>
[ApiController]
[Authorize]
[Route("api/catalog")]
public sealed class CatalogController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public CatalogController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet("games")]
    public async Task<IReadOnlyList<SearchCatalogGamesResponse>> SearchGames([FromQuery] string search, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new SearchCatalogGamesQuery { Search = search }, cancellationToken)).Select(item => item.ToResponse()).ToList();

    /// <summary>The catalog game; 204 No Content when it no longer exists.</summary>
    [HttpGet("games/{catalogId:long}")]
    public async Task<GetCatalogGameResponse?> GetGame(long catalogId, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetCatalogGameQuery { CatalogId = catalogId }, cancellationToken))?.ToResponse();

    [HttpGet("games/{catalogId:long}/editions")]
    public async Task<IReadOnlyList<GetCatalogGameEditionsResponse>> GetGameEditions(long catalogId, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetCatalogGameEditionsQuery { CatalogId = catalogId }, cancellationToken)).Select(item => item.ToResponse()).ToList();

    [HttpGet("games/{catalogId:long}/add-ons")]
    public async Task<IReadOnlyList<GetCatalogGameAddOnsResponse>> GetGameAddOns(long catalogId, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetCatalogGameAddOnsQuery { CatalogId = catalogId }, cancellationToken)).Select(item => item.ToResponse()).ToList();

    /// <summary>The live details (summary, rating, time to beat, screenshots) of a catalog game; 204 No Content when unknown.</summary>
    [HttpGet("games/{catalogId:long}/details")]
    public async Task<GetGameCatalogDetailsResponse?> GetGameDetails(long catalogId, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetGameCatalogDetailsQuery { CatalogId = catalogId }, cancellationToken))?.ToResponse();

    [HttpGet("add-ons")]
    public async Task<IReadOnlyList<SearchCatalogAddOnsResponse>> SearchAddOns([FromQuery] string search, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new SearchCatalogAddOnsQuery { Search = search }, cancellationToken)).Select(item => item.ToResponse()).ToList();

    [HttpGet("consoles")]
    public async Task<IReadOnlyList<SearchCatalogConsolesResponse>> SearchConsoles([FromQuery] string search, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new SearchCatalogConsolesQuery { Search = search }, cancellationToken)).Select(item => item.ToResponse()).ToList();

    /// <summary>The catalog console; 204 No Content when it does not exist.</summary>
    [HttpGet("consoles/{catalogId:long}")]
    public async Task<GetCatalogConsoleResponse?> GetConsole(long catalogId, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetCatalogConsoleQuery { CatalogId = catalogId }, cancellationToken))?.ToResponse();
}
