using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Games;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class GameRefreshTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    /// <summary>Picked from IGDB when it knew little about the game, and renamed by the user.</summary>
    private static readonly AddGameRequest OutdatedGame = Items.Game("Mario's Hat Trick") with
    {
        CatalogId = FakeCatalog.SuperMarioOdyssey,
        Edition = "Wedding Edition",
        Series = "Mario",
        Developers = ["Unknown"],
        ReleaseDate = new ReleaseDateDto(2016),
        ThumbnailUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/chosen.jpg"
    };

    [Fact]
    public async Task Refresh_AndSave_UpdatesTheGameButKeepsItsTitleEditionAndPicture()
    {
        var user = await SignInAsync();
        await user.AddAsync(OutdatedGame);
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync(OutdatedGame.Title);

        await form.RefreshFromCatalogAsync();
        await form.SaveAsync();

        (await user.GetGamesAsync()).Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            OutdatedGame.Title,
            OutdatedGame.Edition,
            OutdatedGame.ThumbnailUrl,
            Series = "Super Mario",
            Genres = new[] { "Platform", "Adventure" },
            Developers = new[] { "Nintendo EPD" },
            Publishers = new[] { "Nintendo" },
            AgeRating = "PEGI 7",
            ReleaseDate = new ReleaseDateDto(2017, 10, 27)
        });
    }

    [Fact]
    public async Task Refresh_FillsInWhatIsKnownForThePlatformAndRegionOfTheCopy()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Biohazard 4", platform: "GameCube") with
        {
            CatalogId = FakeCatalog.ResidentEvil4,
            Region = Region.NtscJ
        });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Biohazard 4");

        await form.RefreshFromCatalogAsync();

        await Expect(form.Field("Age rating")).ToHaveValueAsync("CERO Z");
        await form.ExpectReleaseDateAsync(new DateOnly(2005, 1, 27));
    }

    [Fact]
    public async Task Refresh_WhenIgdbNoLongerKnowsTheGame_SaysSoAndKeepsTheForm()
    {
        var user = await SignInAsync();
        await user.AddAsync(OutdatedGame with { CatalogId = FakeCatalog.UnknownId });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync(OutdatedGame.Title);

        await form.Button("Refresh from IGDB").ClickAsync();

        await Expect(form.Root.GetByText("IGDB no longer knows this game.")).ToBeVisibleAsync();
        await Expect(form.Field("Series")).ToHaveValueAsync("Mario");
    }

    [Fact]
    public async Task Refresh_OfAGameThatIsNotFromIgdb_IsNotOffered()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));

        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await Expect(form.Field("Title")).ToHaveValueAsync("Celeste");
        await Expect(form.Button("Refresh from IGDB")).ToHaveCountAsync(0);
    }
}
