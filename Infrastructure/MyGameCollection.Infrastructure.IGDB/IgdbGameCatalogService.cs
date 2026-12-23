using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB;

/// <summary>Looks up games and consoles on IGDB by their id.</summary>
internal sealed class IgdbGameCatalogService(IgdbClient igdb) : IGameCatalogService
{
    public async Task<CatalogGameDto?> GetGameAsync(long gameId, CancellationToken cancellationToken = default)
    {
        var games = await igdb.QueryAsync<IgdbGame>("games",
            $"fields {IgdbGames.Fields}; where id = {gameId}; limit 1;", cancellationToken);

        return games
            .Where(game => !string.IsNullOrWhiteSpace(game.Name))
            .Select(IgdbGames.ToCatalogGame)
            .FirstOrDefault();
    }

    public async Task<CatalogConsoleDto?> GetConsoleAsync(long consoleId, CancellationToken cancellationToken = default)
    {
        var platforms = await igdb.QueryAsync<IgdbPlatform>("platforms",
            $"fields {IgdbConsoles.Fields}; where id = {consoleId}; limit 1;", cancellationToken);
        var manufacturers = await IgdbManufacturers.FindAsync(igdb, platforms, cancellationToken);

        return platforms
            .Where(platform => !string.IsNullOrWhiteSpace(platform.Name))
            .Select(platform => IgdbConsoles.ToCatalogConsole(platform, manufacturers.GetValueOrDefault(platform.Id)))
            .FirstOrDefault();
    }
}
