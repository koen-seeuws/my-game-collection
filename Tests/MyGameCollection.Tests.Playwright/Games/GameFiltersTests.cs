using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameFiltersTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Status_ShowsOwnedGamesTheWishlistOrBoth()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste", "Hades");

        await App.Toolbar.Option("Owned").ClickAsync();
        await App.ExpectGamesAsync("Celeste");

        await App.Toolbar.Option("Wishlist").ClickAsync();
        await App.ExpectGamesAsync("Hades");

        await App.Toolbar.Option("All").ClickAsync();
        await App.ExpectGamesAsync("Celeste", "Hades");
    }

    [Fact]
    public async Task Filters_ThatLeaveSomething_SayHowMuchAndCanBeCleared()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Genres = ["Platform"] });
        await user.AddAsync(Items.Game("Celeste Classic") with { Genres = ["Platform"] });
        await user.AddAsync(Items.Game("Hades"));
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste", "Celeste Classic", "Hades");
        await Expect(App.Button("Clear filters")).ToBeHiddenAsync();

        await App.SearchField.FillAsync("Celeste");
        await App.Toolbar.ChooseAsync("Genre", "Platform");
        await Expect(Page.GetByText("2 games", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await App.Button("Clear filters").ClickAsync();

        await App.ExpectGamesAsync("Celeste", "Celeste Classic", "Hades");
        await Expect(App.SearchField).ToHaveValueAsync("");
        await Expect(App.Button("Clear filters")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task ClearFilters_WhenNothingMatches_TurnsAllOfThemOff()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Genres = ["Platform"] });
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste");
        await App.SearchField.FillAsync("Hades");
        await App.Toolbar.Option("Wishlist").ClickAsync();
        await App.Toolbar.ChooseAsync("Format", "Digital");
        await App.Toolbar.ChooseAsync("Genre", "Platform");
        await App.Toolbar.ChooseAsync("Players", "Couch co-op");
        await App.Toolbar.ChooseAsync("Play status", "Playing");
        await Expect(Page.GetByText("No games match your filters.")).ToBeVisibleAsync();

        await App.Button("Clear filters").ClickAsync();

        await App.ExpectGamesAsync("Celeste");
        await Expect(App.SearchField).ToHaveValueAsync("");
        await Expect(App.Button("Clear filters")).ToBeHiddenAsync();
    }

    [Theory]
    [InlineData("Physical", "Celeste")]
    [InlineData("Digital", "Hades")]
    [InlineData("Subscription", "Tunic")]
    public async Task Format_ShowsOnlyGamesInThatFormat(string format, string expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades") with { Format = GameFormat.Digital });
        await user.AddAsync(Items.Game("Tunic") with { Format = GameFormat.Subscription });
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste", "Hades", "Tunic");

        await App.Toolbar.ChooseAsync("Format", format);

        await App.ExpectGamesAsync(expected);
    }

    [Theory]
    [InlineData("Couch multiplayer", "Overcooked", "Tekken 3")]
    [InlineData("Couch co-op", "Overcooked")]
    [InlineData("Online multiplayer", "Destiny", "Quake")]
    [InlineData("Online co-op", "Destiny")]
    [InlineData("Single-player", "Gris", "Tekken 3")]
    public async Task Players_ShowsOnlyGamesThatCanBePlayedThatWay(string players, params string[] expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Destiny") with
        {
            Players = new PlayerModesDto { Multiplayer = true, MaxOnlinePlayers = 6, OnlineCoop = true }
        });
        await user.AddAsync(Items.Game("Gris") with { Players = new PlayerModesDto { SinglePlayer = true } });
        await user.AddAsync(Items.Game("Overcooked") with
        {
            Players = new PlayerModesDto { Multiplayer = true, MaxLocalPlayers = 4, CouchCoop = true }
        });
        await user.AddAsync(Items.Game("Quake") with { Players = new PlayerModesDto { Multiplayer = true, MaxOnlinePlayers = 16 } });
        await user.AddAsync(Items.Game("Tekken 3") with
        {
            Players = new PlayerModesDto { SinglePlayer = true, Multiplayer = true, MaxLocalPlayers = 2 }
        });
        await user.AddAsync(Items.Game("Unknown"));
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Destiny", "Gris", "Overcooked", "Quake", "Tekken 3", "Unknown");

        await App.Toolbar.ChooseAsync("Players", players);

        await App.ExpectGamesAsync(expected);
    }

    [Theory]
    [InlineData("Backlog (not started)", "Bastion")]
    [InlineData("Playing", "Celeste")]
    [InlineData("On hold", "Doom")]
    [InlineData("Dropped", "Elden Ring")]
    [InlineData("Completed or 100%", "Firewatch", "Gris")]
    [InlineData("100%", "Gris")]
    [InlineData("Not tracked", "Antichamber")]
    public async Task PlayStatus_ShowsOnlyGamesPlayedThatFar(string playStatus, params string[] expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Antichamber"));
        await user.AddAsync(Items.Game("Bastion") with { PlayStatus = PlayStatus.NotStarted });
        await user.AddAsync(Items.Game("Celeste") with { PlayStatus = PlayStatus.Playing });
        await user.AddAsync(Items.Game("Doom") with { PlayStatus = PlayStatus.OnHold });
        await user.AddAsync(Items.Game("Elden Ring") with { PlayStatus = PlayStatus.Dropped });
        await user.AddAsync(Items.Game("Firewatch") with { PlayStatus = PlayStatus.Completed });
        await user.AddAsync(Items.Game("Gris") with { PlayStatus = PlayStatus.HundredPercent });
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Antichamber", "Bastion", "Celeste", "Doom", "Elden Ring", "Firewatch", "Gris");

        await App.Toolbar.ChooseAsync("Play status", playStatus);

        await App.ExpectGamesAsync(expected);
    }

    [Fact]
    public async Task Filters_Combined_ShowOnlyGamesThatMatchAllOfThem()
    {
        var user = await SignInAsync();
        var match = Items.Game("Celeste") with { Format = GameFormat.Digital, PlayStatus = PlayStatus.Playing };
        await user.AddAsync(match);
        await user.AddAsync(match with { Title = "Celeste Classic", Format = GameFormat.Physical });
        await user.AddAsync(match with { Title = "Celeste 64", PlayStatus = PlayStatus.Dropped });
        await user.AddAsync(match with { Title = "Celeste 2", Status = CollectionStatus.Wishlist });
        await user.AddAsync(match with { Title = "Hades" });
        await App.OpenAsync("/games");
        await Expect(App.ItemTitles).ToHaveCountAsync(5);

        await App.SearchField.FillAsync("Celeste");
        await App.Toolbar.Option("Owned").ClickAsync();
        await App.Toolbar.ChooseAsync("Format", "Digital");
        await App.Toolbar.ChooseAsync("Play status", "Playing");
        await App.ExpectGamesAsync("Celeste");

        await App.Toolbar.ChooseAsync("Format", "All formats");
        await App.ExpectGamesAsync("Celeste", "Celeste Classic");
    }
}
