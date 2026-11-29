using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Services.Barcodes;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.FindGameByBarcode;

/// <summary>Asks the barcode database which catalog game a barcode is, then fetches that game from the catalog.</summary>
public sealed class FindGameByBarcodeQueryHandler(IBarcodeCatalogService barcodes, IGameCatalogService catalog)
    : IQueryHandler<FindGameByBarcodeQuery, FindGameByBarcodeQueryReply?>
{
    public async Task<FindGameByBarcodeQueryReply?> HandleAsync(FindGameByBarcodeQuery query, CancellationToken cancellationToken)
    {
        var barcode = Barcode.Parse(query.Barcode);

        if (await barcodes.FindAsync(barcode, cancellationToken) is not { } match)
            return null;

        if (await catalog.GetGameAsync(match.CatalogGameId, cancellationToken) is not { } game)
            return null;

        return new FindGameByBarcodeQueryReply { Game = ToGameReply(game), PlatformName = match.PlatformName };
    }

    private static FindGameByBarcodeQueryReply.GameReply ToGameReply(CatalogGameDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        ReleaseDate = source.ReleaseDate,
        CoverUrl = source.CoverUrl,
        ThumbnailUrl = source.ThumbnailUrl,
        Platforms = source.Platforms.Select(ToPlatformReply).ToList(),
        Genres = source.Genres,
        Developers = source.Developers,
        Publishers = source.Publishers,
        Series = source.Series,
        Type = source.Type,
        AgeRatings = source.AgeRatings.Select(ToAgeRatingReply).ToList(),
        Players = source.Players
    };

    private static FindGameByBarcodeQueryReply.PlatformReply ToPlatformReply(CatalogPlatformDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Abbreviation = source.Abbreviation,
        Players = source.Players,
        PlayerCountsFromOtherPlatforms = source.PlayerCountsFromOtherPlatforms,
        Releases = source.Releases.Select(ToReleaseReply).ToList()
    };

    private static FindGameByBarcodeQueryReply.ReleaseReply ToReleaseReply(CatalogReleaseDto source) => new()
    {
        Region = source.Region,
        ReleaseDate = source.ReleaseDate
    };

    private static FindGameByBarcodeQueryReply.AgeRatingReply ToAgeRatingReply(CatalogAgeRatingDto source) => new()
    {
        Organization = source.Organization,
        Rating = source.Rating
    };
}
