using Microsoft.Extensions.Options;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.SearchCatalogAddOns;

internal sealed class SearchCatalogAddOnsQueryHandler(IgdbClient igdb, IOptions<IgdbOptions> options)
    : IQueryHandler<SearchCatalogAddOnsQuery, IReadOnlyList<SearchCatalogAddOnsQueryReply>>
{
    public async Task<IReadOnlyList<SearchCatalogAddOnsQueryReply>> HandleAsync(SearchCatalogAddOnsQuery query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Search))
            return [];

        var addOns = await igdb.QueryAsync<IgdbGame>("games",
            $"search {IgdbClient.Quote(query.Search.Trim())}; fields {IgdbGameDetails.AddOnFields}; " +
            $"where game_type = {IgdbGameDetails.AddOnTypeIds}; limit {options.Value.SearchLimit};", cancellationToken);

        return addOns
            .Where(addOn => !string.IsNullOrWhiteSpace(addOn.Name))
            .Select(ToReply)
            .ToList();
    }

    private static SearchCatalogAddOnsQueryReply ToReply(IgdbGame addOn) => new()
    {
        Id = addOn.Id,
        Name = IgdbGameDetails.AddOnName(addOn),
        Type = IgdbGameDetails.AddOnType(addOn),
        GameName = addOn.ParentGame?.Name?.Trim(),
        ReleaseDate = IgdbReleaseDates.First(addOn),
        CoverUrl = IgdbClient.ImageUrl(addOn.Cover?.ImageId, "t_cover_small"),
        ThumbnailUrl = IgdbClient.ImageUrl(addOn.Cover?.ImageId, "t_cover_big")
    };
}
