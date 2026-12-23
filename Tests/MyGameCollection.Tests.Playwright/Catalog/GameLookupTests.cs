using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class GameLookupTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Search_ShowsWhenAndOnWhatTheGamesCameOut()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.SearchCatalogAsync("resident");

        await Expect(form.CatalogResults).ToHaveCountAsync(1);
        await Expect(form.CatalogResults).ToContainTextAsync("Resident Evil 4 (11 Jan 2005)");
        await Expect(form.CatalogResults).ToContainTextAsync("NGC, PS2");
    }

    [Fact]
    public async Task Search_ByPressingEnter_ShowsResultsWithoutSavingTheForm()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.Field("Find the game on IGDB").FillAsync("goat");
        await form.Field("Find the game on IGDB").PressAsync("Enter");

        await Expect(form.CatalogResults).ToContainTextAsync(["Goat Simulator 3"]);
        await Expect(form.Root.GetByText("The Title field is required.")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Search_ForAnUnknownGame_SaysNothingWasFound()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.SearchCatalogAsync("Half-Life 3");

        await Expect(form.Root.GetByText("Nothing found for 'Half-Life 3'. Adjust the search, or fill in the form yourself."))
            .ToBeVisibleAsync();
    }

    [Fact]
    public async Task Search_WhenIgdbFails_SaysSo()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.SearchCatalogAsync(FakeCatalogServer.FailingSearch);

        await Expect(form.Root.GetByText("IGDB could not handle the search (HTTP 500).")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Pick_AndSave_KeepsEverythingIgdbKnows()
    {
        var user = await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.PickFromCatalogAsync("Super Mario Odyssey");
        await form.SaveAsync();

        var game = await user.GetGameAsync("Super Mario Odyssey");
        game.Should().BeEquivalentTo(new
        {
            CatalogId = FakeCatalog.SuperMarioOdyssey,
            Platform = "Nintendo Switch",
            Genres = new[] { "Platform", "Adventure" },
            Developers = new[] { "Nintendo EPD" },
            Publishers = new[] { "Nintendo" },
            Series = "Super Mario",
            Type = GameType.MainGame,
            AgeRating = "PEGI 7",
            ReleaseDate = new ReleaseDateDto(2017, 10, 27),
            Players = new PlayerModesDto { SinglePlayer = true, Multiplayer = true, MaxLocalPlayers = 2, CouchCoop = true }
        });
        game.ThumbnailUrl.Should().EndWith("/odyssey.png");
    }
}
