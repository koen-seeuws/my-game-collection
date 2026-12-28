using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Wishlist;

public sealed class GotItTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public async Task GotIt_ForAGame_MovesItToTheCollection()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");
        var today = Today;

        var dialog = await OpenGotItAsync("/wishlist", "Celeste");
        await dialog.FillAsync("Price paid", "19.99");
        await dialog.Option("Secondhand").ClickAsync();
        await dialog.AddToCollectionAsync();

        await ExpectOffTheWishlistAsync("Celeste");
        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Status = CollectionStatus.Owned,
            PurchaseDate = today,
            PurchasePrice = 19.99m,
            PurchaseOrigin = PurchaseOrigin.Secondhand
        });
    }

    [Fact]
    public async Task GotIt_ForAConsole_MovesItToTheCollection()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Console, "Nintendo GameCube");

        var dialog = await OpenGotItAsync("/wishlist", "Nintendo GameCube");
        await dialog.FillAsync("Price paid", "85");
        await dialog.Option("Secondhand").ClickAsync();
        await dialog.AddToCollectionAsync();

        await ExpectOffTheWishlistAsync("Nintendo GameCube");
        (await user.GetConsoleAsync("Nintendo GameCube")).Should().BeEquivalentTo(new
        {
            Status = CollectionStatus.Owned,
            PurchasePrice = 85m,
            PurchaseOrigin = PurchaseOrigin.Secondhand
        });
    }

    [Fact]
    public async Task GotIt_ForAnAccessory_MovesItToTheCollection()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Accessory, "WaveBird");

        var dialog = await OpenGotItAsync("/wishlist", "WaveBird");
        await dialog.FillAsync("Price paid", "45.5");
        await dialog.Option("New").ClickAsync();
        await dialog.AddToCollectionAsync();

        await ExpectOffTheWishlistAsync("WaveBird");
        (await user.GetAccessoryAsync("WaveBird")).Should().BeEquivalentTo(new
        {
            Status = CollectionStatus.Owned,
            PurchasePrice = 45.5m,
            PurchaseOrigin = PurchaseOrigin.New
        });
    }

    [Fact]
    public async Task GotIt_ForAnAddOn_MovesItToTheCollection()
    {
        var user = await SignInAsync();
        await user.WishForAddOnAsync("Celeste", "Farewell");

        var dialog = await OpenGotItAsync("/wishlist", "Farewell");
        await dialog.FillAsync("Price paid", "4.99");
        await dialog.AddToCollectionAsync();

        await ExpectOffTheWishlistAsync("Farewell");
        (await user.GetGameAsync("Celeste")).AddOns.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Title = "Farewell",
            Status = CollectionStatus.Owned,
            PurchasePrice = 4.99m
        });
    }

    [Theory]
    [InlineData("/games", CollectionItemType.Game)]
    [InlineData("/consoles", CollectionItemType.Console)]
    [InlineData("/accessories", CollectionItemType.Accessory)]
    public async Task GotIt_InTheCollection_ShowsThePriceInsteadOfTheWishlistBadge(string path, CollectionItemType kind)
    {
        var user = await SignInAsync();
        await user.WishForAsync(kind, "Celeste");

        var dialog = await OpenGotItAsync(path, "Celeste");
        await Expect(App.Item("Celeste").WishlistBadge).ToBeVisibleAsync();
        await dialog.FillAsync("Price paid", "19.99");
        await dialog.AddToCollectionAsync();

        await App.ExpectMessageAsync("'Celeste' is now part of the collection!");
        await Expect(App.Item("Celeste").Price).ToContainTextAsync("19,99");
        await Expect(App.Item("Celeste").WishlistBadge).ToBeHiddenAsync();
        await Expect(App.Item("Celeste").GotItButton).ToBeHiddenAsync();
    }

    [Fact]
    public async Task GotIt_OnAnEarlierDate_KeepsThatDate()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");
        var lastMonth = Today.AddMonths(-1);
        var date = new DateOnly(lastMonth.Year, lastMonth.Month, 15);

        var dialog = await OpenGotItAsync("/wishlist", "Celeste");
        await dialog.PickDateInPreviousMonthAsync(date);
        await dialog.AddToCollectionAsync();

        await ExpectOffTheWishlistAsync("Celeste");
        (await user.GetGameAsync("Celeste")).PurchaseDate.Should().Be(date);
    }

    [Theory]
    [InlineData("/wishlist")]
    [InlineData("/games")]
    public async Task GotIt_ForADigitalGame_DoesNotAskWhetherItIsSecondhand(string path)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Format = GameFormat.Digital, Status = CollectionStatus.Wishlist });

        var dialog = await OpenGotItAsync(path, "Celeste");

        await Expect(dialog.Field("Price paid")).ToBeVisibleAsync();
        await Expect(dialog.Option("New")).ToBeHiddenAsync();
        await Expect(dialog.Option("Secondhand")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task GotIt_Cancelled_KeepsTheGameOnTheWishlist()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");

        var dialog = await OpenGotItAsync("/wishlist", "Celeste");
        await dialog.FillAsync("Price paid", "19.99");
        await dialog.Button("Cancel").ClickAsync();

        await Expect(dialog.Root).ToBeHiddenAsync();
        await Expect(App.Item("Celeste").Root).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Status = CollectionStatus.Wishlist,
            PurchasePrice = (decimal?)null
        });
    }

    private async Task<AcquireDialogElement> OpenGotItAsync(string path, string item)
    {
        await App.OpenAsync(path);
        await App.Item(item).GotItButton.ClickAsync();
        return new AcquireDialogElement(App);
    }

    /// <summary>For a test with a single item on the wishlist.</summary>
    private async Task ExpectOffTheWishlistAsync(string item)
    {
        await App.ExpectMessageAsync($"'{item}' is now part of the collection!");
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
    }
}
