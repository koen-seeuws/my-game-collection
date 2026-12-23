using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameSearchTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Theory]
    [InlineData("wind waker")] // Title
    [InlineData("gamecube")] // Platform
    [InlineData("limited")] // Edition
    [InlineData("zelda")] // Series
    [InlineData("adventure")] // Genre
    [InlineData("nintendo ead")] // Developer
    [InlineData("nintendo of europe")] // Publisher
    [InlineData("tingle")] // Add-on
    [InlineData("flea market")] // Notes
    public async Task Search_ForAnythingAboutAGame_FindsIt(string search)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("The Wind Waker", "GameCube") with
        {
            Edition = "Limited Edition",
            Series = "The Legend of Zelda",
            Genres = ["Adventure"],
            Developers = ["Nintendo EAD"],
            Publishers = ["Nintendo of Europe"],
            Notes = "From the flea market."
        });
        await user.AddAsync("The Wind Waker", Items.AddOn("Tingle Tuner"));
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste", "The Wind Waker");

        await App.SearchField.FillAsync(search);

        await App.ExpectGamesAsync("The Wind Waker");
    }

    [Fact]
    public async Task Search_WithoutAMatch_SaysSo()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        await App.SearchField.FillAsync("Zelda");

        await Expect(Page.GetByText("No games match your filters.")).ToBeVisibleAsync();
        await App.ExpectGamesAsync();
    }

    [Fact]
    public async Task Search_Cleared_ShowsAllGamesAgain()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades"));
        await App.OpenAsync("/games");
        await App.SearchField.FillAsync("Hades");
        await App.ExpectGamesAsync("Hades");

        await App.Toolbar.Button("Clear").ClickAsync();

        await App.ExpectGamesAsync("Celeste", "Hades");
        await Expect(App.SearchField).ToHaveValueAsync("");
    }

    [Fact]
    public async Task Games_NoneYet_InvitesToAddTheFirstOne()
    {
        await SignInAsync();
        await App.OpenAsync("/games");

        await Expect(Page.GetByText("No games here yet. Blow on that cartridge and add the first one!")).ToBeVisibleAsync();
    }
}
