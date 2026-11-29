using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.GetCatalogConsole;

public sealed class GetCatalogConsoleQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogConsoleQuery, CatalogConsoleDto?>
{
    public Task<CatalogConsoleDto?> HandleAsync(GetCatalogConsoleQuery query, CancellationToken cancellationToken) =>
        catalog.GetConsoleAsync(query.CatalogId, cancellationToken);
}
