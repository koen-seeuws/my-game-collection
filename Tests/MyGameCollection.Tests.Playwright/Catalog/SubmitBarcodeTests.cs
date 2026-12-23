using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

/// <summary>A game's barcode that ScanDex doesn't know yet can be added there. Every test has a barcode of its own.</summary>
public sealed class SubmitBarcodeTests(TestEnvironment environment) : ScannerTest(environment)
{
    [Fact]
    public async Task PickTheGame_AfterAnUnknownBarcode_AddsItToScanDex()
    {
        const string barcode = "4000000000020";
        var form = await OpenGameFormAsync();
        await ScanAsync(form, barcode);
        await Expect(form.Root.GetByText($"No match for barcode {barcode} yet.")).ToBeVisibleAsync();

        await form.PickFromCatalogAsync("Super Mario Odyssey");
        await Expect(form.Root.GetByText($"Add barcode {barcode} to ScanDex as Super Mario Odyssey on Nintendo Switch?")).ToBeVisibleAsync();
        await form.Button("Add to ScanDex").ClickAsync();

        await Expect(form.Root.GetByText($"Thanks! Barcode {barcode} is now on ScanDex as Super Mario Odyssey on Nintendo Switch."))
            .ToBeVisibleAsync();
        Environment.Catalog.SubmittedBarcodes.Should().Contain(barcode,
            new SubmittedBarcode(FakeCatalog.SuperMarioOdyssey, FakeCatalog.NintendoSwitch));
    }

    /// <summary>ScanDex also needs to know the platform, so there is no button until one is chosen.</summary>
    [Fact]
    public async Task PickAGameOnSeveralPlatforms_AfterAnUnknownBarcode_AddsItForTheChosenPlatform()
    {
        const string barcode = "4000000000037";
        var form = await OpenGameFormAsync();
        await ScanAsync(form, barcode);

        await form.PickFromCatalogAsync("Resident Evil 4");
        await Expect(form.Root.GetByText($"Barcode {barcode} is not on ScanDex yet. Pick the game from IGDB and its platform to add it."))
            .ToBeVisibleAsync();
        await Expect(form.Button("Add to ScanDex")).ToHaveCountAsync(0);
        await form.ReleasedOn("GameCube").ClickAsync();
        await form.Button("Add to ScanDex").ClickAsync();

        await Expect(form.Root.GetByText($"Thanks! Barcode {barcode} is now on ScanDex")).ToBeVisibleAsync();
        Environment.Catalog.SubmittedBarcodes.Should().Contain(barcode,
            new SubmittedBarcode(FakeCatalog.ResidentEvil4, FakeCatalog.GameCube));
    }

    [Fact]
    public async Task Add_ABarcodeThatScanDexRefuses_SaysWhy()
    {
        var form = await OpenGameFormAsync();
        await ScanAsync(form, FakeCatalog.RefusedBarcode);

        await form.PickFromCatalogAsync("Super Mario Odyssey");
        await form.Button("Add to ScanDex").ClickAsync();

        await Expect(form.Root.GetByText("ScanDex could not add the barcode: This barcode is not allowed.")).ToBeVisibleAsync();
        await Expect(form.Root.GetByText("Thanks!")).ToHaveCountAsync(0);
    }
}
