using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Consoles;

public sealed class ConsolesPageTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Consoles_WithoutAny_InviteToAddOne()
    {
        await SignInAsync();

        await App.OpenAsync("/consoles");

        await Expect(Page.GetByText("No consoles yet. Plug one in!")).ToBeVisibleAsync();
        await Expect(App.Button("Add console")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Card_OfAnOwnedConsole_ShowsWhatMattersMost()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube") with { Model = "DOL-101", PurchasePrice = 89.95m, Notes = "Without the handle." }, TestPictures.Blue);

        await App.OpenAsync("/consoles");

        var card = App.Item("GameCube");
        await Expect(card.Subtitle).ToHaveTextAsync("Nintendo · DOL-101");
        await Expect(card.Price).ToContainTextAsync("89,95");
        await Expect(card.NotesIcon).ToBeVisibleAsync();
        await Expect(card.Picture).ToBeVisibleAsync();
        await Expect(card.WishlistBadge).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Card_CountsTheOwnedGamesOfTheConsole()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube"));
        await user.AddAsync(Items.Console("Wii"));
        await user.AddAsync(Items.Game("Pikmin", "GameCube"));
        await user.AddAsync(Items.Game("Luigi's Mansion", "GameCube"));
        await user.AddAsync(Items.Game("Ikaruga", "GameCube") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/consoles");

        await Expect(App.Item("GameCube").Count).ToHaveTextAsync("2");
        await Expect(App.Item("Wii").Root).ToBeVisibleAsync();
        await Expect(App.Item("Wii").Count).ToHaveTextAsync("");
    }

    [Theory]
    [InlineData("dream")]
    [InlineData("sega")]
    [InlineData("hkt-3030")]
    [InlineData("hello kitty")]
    [InlineData("flea market")]
    public async Task Search_FindsConsolesByAnyOfTheirDetails(string search)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Dreamcast", "Sega") with { Model = "HKT-3030", Colour = "Hello Kitty Edition", Notes = "From the flea market." });
        await user.AddAsync(Items.Console("GameCube"));
        await App.OpenAsync("/consoles");
        await Expect(App.ItemTitles).ToHaveCountAsync(2);

        await App.SearchField.FillAsync(search);

        await Expect(App.ItemTitles).ToHaveTextAsync(["Dreamcast"]);
    }

    [Fact]
    public async Task Search_WithoutResults_SaysNothingMatches()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube"));
        await App.OpenAsync("/consoles");
        await Expect(App.ItemTitles).ToHaveCountAsync(1);

        await App.SearchField.FillAsync("Dreamcast");

        await Expect(Page.GetByText("No consoles match your filters.")).ToBeVisibleAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Filters_ThatLeaveSomething_SayHowMuchAndCanBeCleared()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube"));
        await user.AddAsync(Items.Console("Dreamcast") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/consoles");
        await Expect(App.ItemTitles).ToHaveCountAsync(2);

        await App.SearchField.FillAsync("cube");
        await App.Toolbar.Option("Owned").ClickAsync();
        await Expect(Page.GetByText("1 console", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await App.Button("Clear filters").ClickAsync();

        await Expect(App.ItemTitles).ToHaveCountAsync(2);
        await Expect(App.Button("Clear filters")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task StatusFilter_ShowsOwnedOrWantedConsoles()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube"));
        await user.AddAsync(Items.Console("Wii") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/consoles");
        await Expect(App.ItemTitles).ToHaveTextAsync(["GameCube", "Wii"]);

        await App.Toolbar.Option("Owned").ClickAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["GameCube"]);

        await App.Toolbar.Option("Wishlist").ClickAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["Wii"]);

        await App.Toolbar.Option("All").ClickAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["GameCube", "Wii"]);
    }

    [Theory]
    [InlineData("Manufacturer", "NES", "GameCube", "Dreamcast", "PlayStation")]
    [InlineData("System", "Dreamcast", "GameCube", "NES", "PlayStation")]
    [InlineData("Release date", "NES", "Dreamcast", "GameCube", "PlayStation")]
    [InlineData("Most games", "PlayStation", "GameCube", "Dreamcast", "NES")]
    // Unknown comes last.
    [InlineData("Recently added", "NES", "Dreamcast", "GameCube", "PlayStation")]
    public async Task SortBy_OrdersTheConsoles(string sort, params string[] expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("PlayStation", "Sony"));
        await user.AddAsync(Items.Console("GameCube") with { ReleaseDate = new ReleaseDateDto(2002, 5, 3) });
        await user.AddAsync(Items.Console("Dreamcast", "Sega") with { ReleaseDate = new ReleaseDateDto(1999) });
        await user.AddAsync(Items.Console("NES") with { ReleaseDate = new ReleaseDateDto(1986, 9) });
        await user.AddAsync(Items.Game("Rayman", "PlayStation"));
        await user.AddAsync(Items.Game("Spyro the Dragon", "PlayStation"));
        await user.AddAsync(Items.Game("Pikmin", "GameCube"));
        await user.SetAddedAtAsync("PlayStation", null);
        await user.SetAddedAtAsync("GameCube", null);
        await App.OpenAsync("/consoles");

        await App.SortByAsync(sort);

        await Expect(App.ItemTitles).ToHaveTextAsync(expected);
    }

    [Theory]
    [InlineData("System")]
    [InlineData("Release date")]
    [InlineData("Most games")]
    public async Task SortBy_SameSystemOfSeveralManufacturers_PutsTheManufacturersInOrder(string sort)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("3DO", "Panasonic"));
        await user.AddAsync(Items.Console("3DO", "GoldStar"));
        await App.OpenAsync("/consoles");

        await App.SortByAsync(sort);

        await Expect(App.Item("3DO").Subtitle).ToHaveTextAsync(["GoldStar", "Panasonic"]);
    }
}
