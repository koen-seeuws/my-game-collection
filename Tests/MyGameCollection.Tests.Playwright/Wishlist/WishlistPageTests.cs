using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Wishlist;

public sealed class WishlistPageTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private WishlistPage Wishlist => new(Page);

    [Fact]
    public async Task Wishlist_WithEveryKindOfItem_GroupsAndCountsThem()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Accessory, "Zapper");
        await user.WishForAsync(CollectionItemType.Console, "Nintendo GameCube");
        await user.WishForAddOnAsync("Celeste", "Farewell");
        await user.WishForAsync(CollectionItemType.Game, "Tunic");
        await user.WishForAsync(CollectionItemType.Game, "Hades");

        await App.OpenAsync("/wishlist");

        await Expect(App.ItemTitles).ToHaveTextAsync(["Hades", "Tunic", "Farewell", "Nintendo GameCube", "Zapper"]);
        await Expect(Wishlist.Group("Games", 2)).ToBeVisibleAsync();
        await Expect(Wishlist.Group("DLC and expansions", 1)).ToBeVisibleAsync();
        await Expect(Wishlist.Group("Consoles", 1)).ToBeVisibleAsync();
        await Expect(Wishlist.Group("Accessories", 1)).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Wishlist_WithOnlyOwnedItems_SaysThatNothingIsOnIt()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Nintendo Switch"));
        await user.AddAsync(Items.Accessory("Joy-Con"));
        // Its add-on shows when the page has loaded.
        await user.WishForAddOnAsync("Celeste", "Farewell");

        await App.OpenAsync("/wishlist");

        await Expect(App.ItemTitles).ToHaveTextAsync(["Farewell"]);
        await Expect(Page.GetByText("No games on the wishlist.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("No consoles on the wishlist.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("No accessories on the wishlist.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Wishlist_WithoutWishedAddOns_LeavesOutTheirGroup()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");
        await user.AddAsync("Celeste", Items.AddOn("Farewell"));

        await App.OpenAsync("/wishlist");

        await Expect(App.Item("Celeste").Root).ToBeVisibleAsync();
        await Expect(Wishlist.AddOnsGroup).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Wishlist_ShowsAnAddOnWithItsGame()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Bloodborne", "PlayStation 4"));
        await user.AddAsync("Bloodborne", Items.AddOn("The Old Hunters", AddOnType.Expansion) with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/wishlist");

        await Expect(App.Item("The Old Hunters").Subtitle).ToHaveTextAsync("For Bloodborne · PlayStation 4");
        await Expect(App.Item("The Old Hunters").Tags).ToHaveTextAsync(["Expansion", "Digital"]);
    }

    [Fact]
    public async Task Wishlist_SameGameOnSeveralPlatforms_PutsThePlatformsInOrder()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste", "PC") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Game("Celeste", "Nintendo Switch") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/wishlist");

        await Expect(App.Item("Celeste").Subtitle).ToHaveTextAsync(["Nintendo Switch", "PC"]);
    }

    [Fact]
    public async Task Wishlist_SameSystemOfSeveralManufacturers_PutsTheManufacturersInOrder()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("3DO", "Panasonic") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Console("3DO", "GoldStar") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/wishlist");

        await Expect(App.Item("3DO").Subtitle).ToHaveTextAsync(["GoldStar", "Panasonic"]);
    }

    [Fact]
    public async Task Wishlist_ShowsAccessoriesForAnySystemLast()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Accessory, "Arcade stick");
        await user.AddAsync(Items.Accessory("WaveBird") with { Platform = "Nintendo GameCube", Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/wishlist");

        await Expect(App.ItemTitles).ToHaveTextAsync(["WaveBird", "Arcade stick"]);
        await Expect(App.Item("WaveBird").Subtitle).ToHaveTextAsync("Nintendo GameCube");
        await Expect(App.Item("Arcade stick").Subtitle).ToHaveTextAsync("Any system");
    }
}
