using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Wishlist;

public sealed class WishForItemTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private WishlistPage Wishlist => new(Page);

    [Fact]
    public async Task WishForAGame_PutsItOnTheWishlist()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync("Wish for a game", "Add game to wishlist");

        await dialog.FillAsync("Title", "Celeste");
        await dialog.FillAsync("Platform", "Nintendo Switch");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' added.");
        await Expect(Wishlist.Group("Games", 1)).ToBeVisibleAsync();
        await Expect(App.Item("Celeste").Subtitle).ToHaveTextAsync("Nintendo Switch");
        (await user.GetGameAsync("Celeste")).Status.Should().Be(CollectionStatus.Wishlist);
    }

    [Fact]
    public async Task WishForAConsole_PutsItOnTheWishlist()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync("Wish for a console", "Add console to wishlist");

        await dialog.FillAsync("System", "Neo Geo");
        await dialog.FillAsync("Manufacturer", "SNK");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Neo Geo' added.");
        await Expect(Wishlist.Group("Consoles", 1)).ToBeVisibleAsync();
        await Expect(App.Item("Neo Geo").Subtitle).ToHaveTextAsync("SNK");
        (await user.GetConsoleAsync("Neo Geo")).Status.Should().Be(CollectionStatus.Wishlist);
    }

    [Fact]
    public async Task WishForAnAccessory_PutsItOnTheWishlist()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync("Wish for an accessory", "Add accessory to wishlist");

        await dialog.FillAsync("Name", "Memory Card 59");
        await dialog.ChooseAsync("Type", "Memory & storage");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Memory Card 59' added.");
        await Expect(Wishlist.Group("Accessories", 1)).ToBeVisibleAsync();
        await Expect(App.Item("Memory Card 59").Tags).ToHaveTextAsync(["Memory & storage"]);
        (await user.GetAccessoryAsync("Memory Card 59")).Status.Should().Be(CollectionStatus.Wishlist);
    }

    [Theory]
    [InlineData("Wish for a game", "Add game to wishlist")]
    [InlineData("Wish for a console", "Add console to wishlist")]
    [InlineData("Wish for an accessory", "Add accessory to wishlist")]
    public async Task WishForAnItem_AsksNothingAboutThePurchase(string button, string title)
    {
        await SignInAsync();

        var dialog = await OpenFormAsync(button, title);

        await Expect(dialog.Field("Status")).ToHaveValueAsync("Wishlist");
        await Expect(dialog.Field("Purchase date")).ToBeHiddenAsync();
        await Expect(dialog.Field("Price paid")).ToBeHiddenAsync();
        await Expect(dialog.Option("Secondhand")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task WishForAGame_Cancelled_AddsNothing()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync("Wish for a game", "Add game to wishlist");

        await dialog.FillAsync("Title", "Celeste");
        await dialog.FillAsync("Platform", "Nintendo Switch");
        await dialog.ConfirmAsync("Cancel");

        await Expect(Wishlist.Group("Games", 0)).ToBeVisibleAsync();
        (await user.GetGamesAsync()).Should().BeEmpty();
    }

    private async Task<DialogElement> OpenFormAsync(string button, string title)
    {
        await App.OpenAsync("/wishlist");
        await App.Button(button).ClickAsync();
        return App.Dialog(title);
    }
}
