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
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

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
    public Task<IReadOnlyList<CatalogGameDto>> SearchGames([FromQuery] string search, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new SearchCatalogGamesQuery { Search = search }, cancellationToken);

    /// <summary>The catalog game; 204 No Content when it no longer exists.</summary>
    [HttpGet("games/{catalogId:long}")]
    public Task<CatalogGameDto?> GetGame(long catalogId, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetCatalogGameQuery { CatalogId = catalogId }, cancellationToken);

    [HttpGet("games/{catalogId:long}/editions")]
    public Task<IReadOnlyList<CatalogGameEditionDto>> GetGameEditions(long catalogId, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetCatalogGameEditionsQuery { CatalogId = catalogId }, cancellationToken);

    [HttpGet("games/{catalogId:long}/add-ons")]
    public Task<IReadOnlyList<CatalogAddOnDto>> GetGameAddOns(long catalogId, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetCatalogGameAddOnsQuery { CatalogId = catalogId }, cancellationToken);

    /// <summary>The live details (summary, rating, time to beat, screenshots) of a catalog game; 204 No Content when unknown.</summary>
    [HttpGet("games/{catalogId:long}/details")]
    public Task<GameCatalogDetailsDto?> GetGameDetails(long catalogId, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetGameCatalogDetailsQuery { CatalogId = catalogId }, cancellationToken);

    [HttpGet("add-ons")]
    public Task<IReadOnlyList<CatalogAddOnDto>> SearchAddOns([FromQuery] string search, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new SearchCatalogAddOnsQuery { Search = search }, cancellationToken);

    [HttpGet("consoles")]
    public Task<IReadOnlyList<CatalogConsoleDto>> SearchConsoles([FromQuery] string search, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new SearchCatalogConsolesQuery { Search = search }, cancellationToken);

    /// <summary>The catalog console; 204 No Content when it does not exist.</summary>
    [HttpGet("consoles/{catalogId:long}")]
    public Task<CatalogConsoleDto?> GetConsole(long catalogId, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetCatalogConsoleQuery { CatalogId = catalogId }, cancellationToken);
}
