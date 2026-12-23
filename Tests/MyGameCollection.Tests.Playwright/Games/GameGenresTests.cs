using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameGenresTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task GenreFilter_OffersTheGenresInUse_AndShowsOnlyGamesOfOne()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Genres = ["Platform", "Indie"] });
        await user.AddAsync(Items.Game("Hades") with { Genres = ["Indie"] });
        await user.AddAsync(Items.Game("Tetris"));
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste", "Hades", "Tetris");

        await App.Toolbar.Field("Genre").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Option)).ToHaveTextAsync(["All genres", "Indie", "Platform"]);
        await App.Toolbar.ListOption("Indie").ClickAsync();

        await App.ExpectGamesAsync("Celeste", "Hades");
    }

    [Fact]
    public async Task GenreFilter_WithoutGenresInUse_IsLeftOut()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        await App.ExpectGamesAsync("Celeste");
        await Expect(App.Toolbar.Field("Format")).ToBeVisibleAsync();
        await Expect(App.Toolbar.Field("Genre")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Edit_SeveralGenres_KeepsTheOnesTicked()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Genres = ["Puzzle"] });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.ToggleOptionsAsync("Genres", "Adventure", "Platform", "Puzzle");
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).Genres.Should().BeEquivalentTo("Adventure", "Platform");
    }
}
