using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.GetCatalogGameAddOns;

internal sealed class GetCatalogGameAddOnsQueryHandler(IgdbClient igdb)
    : IQueryHandler<GetCatalogGameAddOnsQuery, IReadOnlyList<GetCatalogGameAddOnsQueryReply>>
{
    public async Task<IReadOnlyList<GetCatalogGameAddOnsQueryReply>> HandleAsync(GetCatalogGameAddOnsQuery query, CancellationToken cancellationToken)
    {
        var addOns = await igdb.QueryAsync<IgdbGame>("games",
            $"fields {IgdbGameDetails.AddOnFields}; where parent_game = {query.CatalogId} & game_type = {IgdbGameDetails.AddOnTypeIds}; " +
            "sort first_release_date asc; limit 200;", cancellationToken);

        return addOns
            .Where(addOn => !string.IsNullOrWhiteSpace(addOn.Name))
            .Select(ToReply)
            .ToList();
    }

    private static GetCatalogGameAddOnsQueryReply ToReply(IgdbGame addOn) => new()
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
