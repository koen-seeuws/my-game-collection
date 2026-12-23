using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class CameraTests(TestEnvironment environment) : ScannerTest(environment)
{
    private const string Instructions = "Hold the barcode on the box inside the frame.";

    [Fact]
    public async Task Scan_WithoutABarcodeInSight_KeepsTheCameraOnUntilThereIsOne()
    {
        var form = await OpenGameFormAsync();
        await form.Button("Scan barcode").ClickAsync();
        await Expect(form.Root.GetByText(Instructions)).ToBeVisibleAsync();
        (await Camera.IsOnAsync()).Should().BeTrue();

        await Camera.ShowBarcodeAsync(FakeCatalog.SuperMarioOdysseyBarcode);

        await Expect(form.Field("Title")).ToHaveValueAsync("Super Mario Odyssey");
        await Expect(form.Button("Close camera")).ToHaveCountAsync(0);
        await Camera.ExpectOffAsync();
    }

    [Fact]
    public async Task CloseCamera_TurnsItOffAndGoesBackToTheForm()
    {
        var form = await OpenGameFormAsync();
        await form.Button("Scan barcode").ClickAsync();
        await Expect(form.Root.GetByText(Instructions)).ToBeVisibleAsync();

        await form.Button("Close camera").ClickAsync();

        await Expect(form.Root.GetByText(Instructions)).ToHaveCountAsync(0);
        await Expect(form.Field("Title")).ToBeVisibleAsync();
        await Camera.ExpectOffAsync();
    }

    [Fact]
    public async Task CancelTheForm_WhileScanning_TurnsTheCameraOff()
    {
        var form = await OpenGameFormAsync();
        await form.Button("Scan barcode").ClickAsync();
        await Expect(form.Root.GetByText(Instructions)).ToBeVisibleAsync();

        await form.ConfirmAsync("Cancel");

        await Camera.ExpectOffAsync();
    }

    [Theory]
    [InlineData("NotAllowedError", "Permission denied",
        "The camera is blocked. Allow camera access for this site in your browser, then try again.")]
    [InlineData("NotFoundError", "Requested device not found", "No camera was found on this device.")]
    [InlineData("NotReadableError", "Could not start video source", "The camera is in use by another app. Close it and try again.")]
    public async Task Scan_WhenTheCameraDoesNotStart_ExplainsWhy(string error, string browserMessage, string explanation)
    {
        var form = await OpenGameFormAsync();
        await Camera.BreakAsync(error, browserMessage);

        await form.Button("Scan barcode").ClickAsync();

        await Expect(form.Root.GetByText(explanation)).ToBeVisibleAsync();
        await Expect(form.Button("Try again")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task TryAgain_OnceTheCameraIsAllowed_Scans()
    {
        var form = await OpenGameFormAsync();
        await Camera.BreakAsync("NotAllowedError", "Permission denied");
        await ScanAsync(form, FakeCatalog.SuperMarioOdysseyBarcode);
        await Expect(form.Button("Try again")).ToBeVisibleAsync();

        await Camera.RepairAsync();
        await form.Button("Try again").ClickAsync();

        await Expect(form.Field("Title")).ToHaveValueAsync("Super Mario Odyssey");
    }
}
