using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameCardTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Card_ShowsPlatformEditionAndReleaseYear()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with
        {
            Edition = "Collector's Edition",
            ReleaseDate = new ReleaseDateDto(2018, 1, 25)
        });
        await App.OpenAsync("/games");

        await Expect(App.Item("Celeste").Subtitle).ToHaveTextAsync("Nintendo Switch · Collector's Edition · 2018");
    }

    [Fact]
    public async Task Card_TagsPlayStatusFormatAndAddOns()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Format = GameFormat.Digital, PlayStatus = PlayStatus.OnHold });
        await user.AddAsync("Celeste", Items.AddOn("Farewell"));
        await user.AddAsync("Celeste", Items.AddOn("Soundtrack") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/games");

        await Expect(App.Item("Celeste").Tags).ToHaveTextAsync(["On hold", "Digital", "2 add-ons"]);
    }

    [Fact]
    public async Task Card_OfAPlainPhysicalGame_HasNothingExtra()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var card = App.Item("Celeste");

        await Expect(card.Subtitle).ToHaveTextAsync("Nintendo Switch");
        await Expect(card.Tags).ToHaveCountAsync(0);
        await Expect(card.Price).ToBeHiddenAsync();
        await Expect(card.NotesIcon).ToBeHiddenAsync();
        await Expect(card.WishlistBadge).ToBeHiddenAsync();
        await Expect(card.GotItButton).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Card_OnlyOffersToOpenTheGame()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PurchasePrice = 39.95m, Notes = "From the flea market." });
        await App.OpenAsync("/games");

        await Expect(App.Item("Celeste").OpenButton).ToBeVisibleAsync();
        await Expect(App.Item("Celeste").Buttons).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task Card_ShowsThePricePaid()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PurchasePrice = 39.95m });
        await App.OpenAsync("/games");

        await Expect(App.Item("Celeste").Price).ToHaveTextAsync("39,95 €");
    }

    [Fact]
    public async Task Card_WithNotes_ShowsThemWhenPointingAtTheIcon()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Notes = "From the flea market." });
        await App.OpenAsync("/games");

        await App.Item("Celeste").NotesIcon.HoverAsync();

        await Expect(Page.GetByText("From the flea market.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Card_OfAWishlistGame_HasABadge()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/games");

        await Expect(App.Item("Celeste").WishlistBadge).ToBeVisibleAsync();
        await Expect(App.Item("Celeste").GotItButton).ToBeVisibleAsync();
    }
}
