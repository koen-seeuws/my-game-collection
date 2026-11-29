using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.SubmitGameBarcode;
using MyGameCollection.Application.Abstractions.Services.Barcodes;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.SubmitGameBarcode;

/// <summary>
/// Adds a barcode's match to the barcode database. The game and platform names are taken from the catalog, so the
/// database gets the catalog's own naming whatever the user typed in the form.
/// </summary>
[NonTransactional]
public sealed class SubmitGameBarcodeCommandHandler(IBarcodeCatalogService barcodes, IGameCatalogService catalog)
    : ICommandHandler<SubmitGameBarcodeCommand>
{
    public async Task HandleAsync(SubmitGameBarcodeCommand command, CancellationToken cancellationToken)
    {
        var barcode = Barcode.Parse(command.Barcode);

        var game = await catalog.GetGameAsync(command.CatalogGameId, cancellationToken)
            ?? throw new InvalidOperationException("IGDB does not know this game (any more). Pick it again.");

        var platform = game.Platforms.FirstOrDefault(p => p.Id == command.CatalogPlatformId)
            ?? throw new InvalidOperationException($"IGDB does not list {game.Name} on that platform. Pick one it was released on.");

        // ScanDex is shared: don't overwrite a match someone added since the lookup.
        if (await barcodes.FindAsync(barcode, cancellationToken) is { } existing)
            throw new InvalidOperationException($"ScanDex already knows barcode {barcode} as '{existing.GameName}'.");

        await barcodes.SubmitAsync(new NewBarcodeMatchDto
        {
            Barcode = barcode,
            CatalogGameId = game.Id,
            GameName = game.Name,
            CatalogPlatformId = command.CatalogPlatformId,
            PlatformName = platform.Name
        }, cancellationToken);
    }
}
