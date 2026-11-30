using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>CatalogController</c> (<c>api/catalog</c>), the external catalog (IGDB).</summary>
/// <remarks>Every method throws <see cref="CatalogUnavailableException"/> when IGDB can't be reached.</remarks>
public sealed class CatalogApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<SearchCatalogGamesResponse>> SearchGamesAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<SearchCatalogGamesResponse>>($"api/catalog/games?search={Escape(search)}", cancellationToken);

    /// <summary>The catalog game; <c>null</c> when it no longer exists.</summary>
    public Task<GetCatalogGameResponse?> GetGameAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<GetCatalogGameResponse>($"api/catalog/games/{catalogId}", cancellationToken);

    public Task<IReadOnlyList<GetCatalogGameEditionsResponse>> GetGameEditionsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetCatalogGameEditionsResponse>>($"api/catalog/games/{catalogId}/editions", cancellationToken);

    public Task<IReadOnlyList<GetCatalogGameAddOnsResponse>> GetGameAddOnsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetCatalogGameAddOnsResponse>>($"api/catalog/games/{catalogId}/add-ons", cancellationToken);

    /// <summary>The live details of a catalog game; <c>null</c> when the catalog doesn't know it.</summary>
    public Task<GetGameCatalogDetailsResponse?> GetGameDetailsAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<GetGameCatalogDetailsResponse>($"api/catalog/games/{catalogId}/details", cancellationToken);

    public Task<IReadOnlyList<SearchCatalogAddOnsResponse>> SearchAddOnsAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<SearchCatalogAddOnsResponse>>($"api/catalog/add-ons?search={Escape(search)}", cancellationToken);

    public Task<IReadOnlyList<SearchCatalogConsolesResponse>> SearchConsolesAsync(string search, CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<SearchCatalogConsolesResponse>>($"api/catalog/consoles?search={Escape(search)}", cancellationToken);

    /// <summary>The catalog console; <c>null</c> when it does not exist.</summary>
    public Task<GetCatalogConsoleResponse?> GetConsoleAsync(long catalogId, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<GetCatalogConsoleResponse>($"api/catalog/consoles/{catalogId}", cancellationToken);
}
