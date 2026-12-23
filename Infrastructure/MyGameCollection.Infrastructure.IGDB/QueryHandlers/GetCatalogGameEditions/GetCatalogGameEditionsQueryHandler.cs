using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.GetCatalogGameEditions;

internal sealed class GetCatalogGameEditionsQueryHandler(IgdbClient igdb)
    : IQueryHandler<GetCatalogGameEditionsQuery, IReadOnlyList<GetCatalogGameEditionsQueryReply>>
{
    public async Task<IReadOnlyList<GetCatalogGameEditionsQueryReply>> HandleAsync(GetCatalogGameEditionsQuery query, CancellationToken cancellationToken)
    {
        // Editions are games of their own on IGDB, pointing to the standard release through version_parent.
        var editions = await igdb.QueryAsync<IgdbGame>("games",
            $"fields name, version_title, first_release_date, {IgdbReleaseDates.Fields("release_dates")}, cover.image_id; " +
            $"where version_parent = {query.CatalogId}; sort first_release_date asc; limit 50;", cancellationToken);

        return editions
            .Select(edition => (edition, title: EditionTitle(edition)))
            .Where(e => e.title is not null)
            .Select(e => new GetCatalogGameEditionsQueryReply
            {
                Id = e.edition.Id,
                Edition = e.title!,
                ReleaseDate = IgdbReleaseDates.First(e.edition),
                CoverUrl = IgdbClient.ImageUrl(e.edition.Cover?.ImageId, "t_cover_small"),
                ThumbnailUrl = IgdbClient.ImageUrl(e.edition.Cover?.ImageId, "t_cover_big")
            })
            .ToList();
    }

    /// <summary>
    /// The edition's own name: IGDB's version_title ("Pre-Udder Edition"), or else whatever follows the
    /// colon in the full name ("Goat Simulator 3: Pre-Udder Edition").
    /// </summary>
    private static string? EditionTitle(IgdbGame edition)
    {
        if (!string.IsNullOrWhiteSpace(edition.VersionTitle))
            return edition.VersionTitle.Trim();

        var colon = edition.Name?.LastIndexOf(':') ?? -1;
        return colon >= 0 && colon < edition.Name!.Length - 1 ? edition.Name[(colon + 1)..].Trim() : edition.Name?.Trim();
    }
}
