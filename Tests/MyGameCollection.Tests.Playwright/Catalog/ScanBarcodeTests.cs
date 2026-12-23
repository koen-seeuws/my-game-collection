using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class ScanBarcodeTests(TestEnvironment environment) : ScannerTest(environment)
{
    /// <summary>The game came out on several platforms: the barcode says which one this box is for.</summary>
    [Fact]
    public async Task Scan_TheBoxOfAGame_FillsInTheGameAndItsPlatform()
    {
        var form = await OpenGameFormAsync();

        await ScanAsync(form, FakeCatalog.ResidentEvil4Barcode);

        await Expect(form.Root.GetByText($"Barcode {FakeCatalog.ResidentEvil4Barcode} is 'Resident Evil 4'.")).ToBeVisibleAsync();
        await Expect(form.Field("Title")).ToHaveValueAsync("Resident Evil 4");
        await Expect(form.Field("Platform")).ToHaveValueAsync("GameCube");
        await Expect(form.Field("Series")).ToHaveValueAsync("Resident Evil");
    }

    [Fact]
    public async Task Scan_TheBoxOfAGame_FillsInTheConsoleItIsFor()
    {
        var form = await OpenConsoleFormAsync();

        await ScanAsync(form, FakeCatalog.SuperMarioOdysseyBarcode);

        await Expect(form.Root.GetByText($"Barcode {FakeCatalog.SuperMarioOdysseyBarcode} is 'Nintendo Switch'.")).ToBeVisibleAsync();
        await Expect(form.Field("System")).ToHaveValueAsync("Nintendo Switch");
        await Expect(form.Field("Manufacturer")).ToHaveValueAsync("Nintendo");
    }

    [Fact]
    public async Task Scan_AnUnknownBarcodeForAConsole_SuggestsToSearch()
    {
        const string barcode = "4000000000044";
        var form = await OpenConsoleFormAsync();

        await ScanAsync(form, barcode);

        await Expect(form.Root.GetByText($"No match for barcode {barcode} yet. Search by name, or fill in the form yourself."))
            .ToBeVisibleAsync();
    }

    [Fact]
    public async Task Scan_SomethingElseThanAGameBarcode_SaysWhatToScan()
    {
        var form = await OpenGameFormAsync();

        await ScanAsync(form, "1234567");

        await Expect(form.Root.GetByText("'1234567' is not a game barcode. Scan the EAN or UPC barcode on the box.")).ToBeVisibleAsync();
    }
}
