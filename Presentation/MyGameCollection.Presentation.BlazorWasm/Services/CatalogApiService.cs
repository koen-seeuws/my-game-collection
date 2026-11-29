using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Queries.GetGameCatalogDetails;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>CatalogController</c> (<c>api/catalog</c>), the external catalog (IGDB).</summary>
/// <remarks>Every method throws <see cref="Application.Abstractions.Services.CatalogUnavailableException"/> when IGDB can't be reached.</remarks>
public sealed class CatalogApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<CatalogGameDto>> SearchGamesAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogGameDto>>($"api/catalog/games?search={Escape(search)}", cancellationToken);

    /// <summary>The catalog game; <c>null</c> when it no longer exists.</summary>
    public Task<CatalogGameDto?> GetGameAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<CatalogGameDto>($"api/catalog/games/{catalogId}", cancellationToken);

    public Task<IReadOnlyList<CatalogGameEditionDto>> GetGameEditionsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogGameEditionDto>>($"api/catalog/games/{catalogId}/editions", cancellationToken);

    public Task<IReadOnlyList<CatalogAddOnDto>> GetGameAddOnsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogAddOnDto>>($"api/catalog/games/{catalogId}/add-ons", cancellationToken);

    /// <summary>The live details of a catalog game; <c>null</c> when the catalog doesn't know it.</summary>
    public Task<GameCatalogDetailsDto?> GetGameDetailsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<GameCatalogDetailsDto>($"api/catalog/games/{catalogId}/details", cancellationToken);

    public Task<IReadOnlyList<CatalogAddOnDto>> SearchAddOnsAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogAddOnDto>>($"api/catalog/add-ons?search={Escape(search)}", cancellationToken);

    public Task<IReadOnlyList<CatalogConsoleDto>> SearchConsolesAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogConsoleDto>>($"api/catalog/consoles?search={Escape(search)}", cancellationToken);

    /// <summary>The catalog console; <c>null</c> when it does not exist.</summary>
    public Task<CatalogConsoleDto?> GetConsoleAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<CatalogConsoleDto>($"api/catalog/consoles/{catalogId}", cancellationToken);
}
