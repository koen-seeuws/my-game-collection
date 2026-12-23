namespace MyGameCollection.Application.Abstractions.Services.GameCatalog;

/// <summary>An external catalog of games and consoles (IGDB), to look one up that is already known by its id.</summary>
public interface IGameCatalogService
{
    /// <summary>The catalog game <paramref name="gameId"/>; empty when it does not exist (anymore).</summary>
    /// <exception cref="CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
    Task<CatalogGameDto?> GetGameAsync(long gameId, CancellationToken cancellationToken = default);

    /// <summary>The catalog console (platform) <paramref name="consoleId"/>; empty when it does not exist.</summary>
    /// <exception cref="CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
    Task<CatalogConsoleDto?> GetConsoleAsync(long consoleId, CancellationToken cancellationToken = default);
}
