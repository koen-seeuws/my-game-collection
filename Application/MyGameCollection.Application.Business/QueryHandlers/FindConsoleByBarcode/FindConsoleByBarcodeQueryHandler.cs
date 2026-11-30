using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.FindConsoleByBarcode;
using MyGameCollection.Application.Abstractions.Services.Barcodes;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.FindConsoleByBarcode;

/// <summary>Asks the barcode database which catalog platform a barcode is for, then fetches that console from the catalog.</summary>
public sealed class FindConsoleByBarcodeQueryHandler(IBarcodeCatalogService barcodes, IGameCatalogService catalog)
    : IQueryHandler<FindConsoleByBarcodeQuery, FindConsoleByBarcodeQueryReply?>
{
    public async Task<FindConsoleByBarcodeQueryReply?> HandleAsync(FindConsoleByBarcodeQuery query, CancellationToken cancellationToken)
    {
        var barcode = Barcode.Parse(query.Barcode);

        if (await barcodes.FindAsync(barcode, cancellationToken) is not { CatalogPlatformId: { } platformId })
            return null;

        return await catalog.GetConsoleAsync(platformId, cancellationToken) is { } console ? ToReply(console) : null;
    }

    private static FindConsoleByBarcodeQueryReply ToReply(CatalogConsoleDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Abbreviation = source.Abbreviation,
        AlternativeName = source.AlternativeName,
        Manufacturer = source.Manufacturer,
        ReleaseDate = source.ReleaseDate,
        LogoUrl = source.LogoUrl,
        ThumbnailUrl = source.ThumbnailUrl,
        Versions = source.Versions.Select(ToVersionReply).ToList()
    };

    private static FindConsoleByBarcodeQueryReply.VersionReply ToVersionReply(CatalogConsoleVersionDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        ReleaseDate = source.ReleaseDate,
        LogoUrl = source.LogoUrl,
        ThumbnailUrl = source.ThumbnailUrl
    };
}
