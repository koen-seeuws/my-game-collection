using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class ConsoleRefreshTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private static readonly AddConsoleRequest OutdatedConsole = Items.Console("My Switch", manufacturer: "Unknown") with
    {
        CatalogId = FakeCatalog.NintendoSwitch,
        Model = "Lite",
        ReleaseDate = new ReleaseDateDto(2018),
        ThumbnailUrl = "https://images.igdb.com/igdb/image/upload/t_logo_med/chosen.jpg"
    };

    [Fact]
    public async Task Refresh_AndSave_UpdatesTheConsoleForItsModelButKeepsItsNameAndPicture()
    {
        var user = await SignInAsync();
        await user.AddAsync(OutdatedConsole);
        await App.OpenAsync("/consoles");
        var form = await App.OpenEditFormAsync(OutdatedConsole.Name);

        await form.RefreshFromCatalogAsync();
        await Expect(form.Version("Nintendo Switch Lite")).ToHaveAttributeAsync("aria-pressed", "true");
        await form.SaveAsync();

        (await user.GetConsoleAsync(OutdatedConsole.Name)).Should().BeEquivalentTo(new
        {
            Manufacturer = "Nintendo",
            Model = "Lite",
            OutdatedConsole.ThumbnailUrl,
            ReleaseDate = new ReleaseDateDto(2019, 9, 20)
        });
    }

    [Fact]
    public async Task Refresh_WhenIgdbNoLongerKnowsTheConsole_SaysSoAndKeepsTheForm()
    {
        var user = await SignInAsync();
        await user.AddAsync(OutdatedConsole with { CatalogId = FakeCatalog.UnknownId });
        await App.OpenAsync("/consoles");
        var form = await App.OpenEditFormAsync(OutdatedConsole.Name);

        await form.Button("Refresh from IGDB").ClickAsync();

        await Expect(form.Root.GetByText("IGDB no longer knows this console.")).ToBeVisibleAsync();
        await Expect(form.Field("Manufacturer")).ToHaveValueAsync("Unknown");
    }
}
