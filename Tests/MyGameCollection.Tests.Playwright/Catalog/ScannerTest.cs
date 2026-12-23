using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

/// <summary>A test in which somebody who is signed in scans barcodes with a <see cref="FakeCamera"/>.</summary>
public abstract class ScannerTest(TestEnvironment environment) : PlaywrightTest(environment)
{
    protected FakeCamera Camera { get; private set; } = default!;

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        Camera = await FakeCamera.InstallAsync(Page);
        await SignInAsync();
    }

    protected Task<DialogElement> OpenGameFormAsync() => App.OpenAddFormAsync("/games", "Add game");

    protected Task<DialogElement> OpenConsoleFormAsync() => App.OpenAddFormAsync("/consoles", "Add console");

    protected async Task ScanAsync(DialogElement form, string barcode)
    {
        await Camera.ShowBarcodeAsync(barcode);
        await form.Button("Scan barcode").ClickAsync();
    }
}
