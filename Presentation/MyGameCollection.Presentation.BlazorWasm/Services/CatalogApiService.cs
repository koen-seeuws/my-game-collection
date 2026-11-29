using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>CatalogController</c> (<c>api/catalog</c>), the external catalog (IGDB).</summary>
/// <remarks>Every method throws <see cref="CatalogUnavailableException"/> when IGDB can't be reached.</remarks>
public sealed class CatalogApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<CatalogGameResponse>> SearchGamesAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogGameResponse>>($"api/catalog/games?search={Escape(search)}", cancellationToken);

    /// <summary>The catalog game; <c>null</c> when it no longer exists.</summary>
    public Task<CatalogGameResponse?> GetGameAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<CatalogGameResponse>($"api/catalog/games/{catalogId}", cancellationToken);

    public Task<IReadOnlyList<CatalogGameEditionResponse>> GetGameEditionsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogGameEditionResponse>>($"api/catalog/games/{catalogId}/editions", cancellationToken);

    public Task<IReadOnlyList<CatalogAddOnResponse>> GetGameAddOnsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogAddOnResponse>>($"api/catalog/games/{catalogId}/add-ons", cancellationToken);

    /// <summary>The live details of a catalog game; <c>null</c> when the catalog doesn't know it.</summary>
    public Task<CatalogGameDetailsResponse?> GetGameDetailsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<CatalogGameDetailsResponse>($"api/catalog/games/{catalogId}/details", cancellationToken);

    public Task<IReadOnlyList<CatalogAddOnResponse>> SearchAddOnsAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogAddOnResponse>>($"api/catalog/add-ons?search={Escape(search)}", cancellationToken);

    public Task<IReadOnlyList<CatalogConsoleResponse>> SearchConsolesAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<CatalogConsoleResponse>>($"api/catalog/consoles?search={Escape(search)}", cancellationToken);

    /// <summary>The catalog console; <c>null</c> when it does not exist.</summary>
    public Task<CatalogConsoleResponse?> GetConsoleAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<CatalogConsoleResponse>($"api/catalog/consoles/{catalogId}", cancellationToken);
}
