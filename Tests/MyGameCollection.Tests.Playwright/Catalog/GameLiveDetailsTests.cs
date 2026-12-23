using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

/// <summary>What IGDB knows of a game right now, below the stored details of the game.</summary>
public sealed class GameLiveDetailsTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Details_ShowTheRatingTimeToBeatAndSummary()
    {
        var details = await OpenGameAsync(FakeCatalog.SuperMarioOdyssey);

        await Expect(details.Detail("Rating")).ToHaveTextAsync("91 / 100 · 2.102 ratings");
        await Expect(details.Detail("Time to beat")).ToHaveTextAsync("Rushed 10 h · Normal 13 h · 100% 60 h");
        await Expect(details.Detail("Summary")).ToHaveTextAsync("Mario and Cappy travel the world to stop a royal wedding.");
    }

    [Fact]
    public async Task Details_LinkToIgdbAndToTheScreenshotsInFull()
    {
        var details = await OpenGameAsync(FakeCatalog.SuperMarioOdyssey);

        await Expect(Link(details, "View on IGDB")).ToHaveAttributeAsync("href", "https://www.igdb.com/games/super-mario-odyssey");
        var screenshots = Link(details, "Screenshot");
        await Expect(screenshots).ToHaveCountAsync(2);
        await Expect(screenshots.First).ToHaveAttributeAsync("href",
            "https://images.igdb.com/igdb/image/upload/t_1080p/odyssey-1.png");
    }

    /// <summary>IGDB doesn't know the first game, and has no rating, summary or screenshots of the second one.</summary>
    [Theory]
    [InlineData(FakeCatalog.UnknownId)]
    [InlineData(FakeCatalog.GoatSimulator3)]
    public async Task Details_WhenIgdbHasNothingToTell_LeaveItOut(long catalogId)
    {
        DialogElement details = default!;
        await Page.RunAndWaitForResponseAsync(async () => details = await OpenGameAsync(catalogId),
            response => response.Url.EndsWith($"/api/catalog/games/{catalogId}/details", StringComparison.Ordinal));

        await Expect(details.Detail("Platform")).ToBeVisibleAsync();
        await Expect(details.Root.GetByText("From IGDB")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Details_OfAGameThatIsNotFromIgdb_ShowNothingFromIgdb()
    {
        var details = await OpenGameAsync(catalogId: null);

        await Expect(details.Detail("Platform")).ToBeVisibleAsync();
        await Expect(details.Root.GetByText("From IGDB")).ToHaveCountAsync(0);
    }

    private async Task<DialogElement> OpenGameAsync(long? catalogId)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("My game") with { CatalogId = catalogId });
        await App.OpenAsync("/games");
        return await App.OpenDetailsAsync("My game");
    }

    private static ILocator Link(DialogElement details, string name) =>
        details.Root.GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = name, Exact = true });
}
