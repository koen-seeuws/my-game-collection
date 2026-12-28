using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;
using MyGameCollection.Tests.Playwright.Wishlist;

namespace MyGameCollection.Tests.Playwright.Navigation;

/// <summary>After an item is edited, the page shows it in the middle of the screen, wherever its card is now.</summary>
public sealed class ShowEditedItemTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    /// <summary>"Item 01" to "Item 40": more than fit on the screen, so also the ones halfway can be in the middle of it.</summary>
    private static readonly IReadOnlyList<string> Names = Enumerable.Range(1, 40).Select(number => $"Item {number:00}").ToList();

    [Theory]
    [InlineData("/games", CollectionItemType.Game, "Title")]
    [InlineData("/consoles", CollectionItemType.Console, "System")]
    [InlineData("/accessories", CollectionItemType.Accessory, "Name")]
    [InlineData("/wishlist", CollectionItemType.Game, "Title")]
    [InlineData("/wishlist", CollectionItemType.Console, "System")]
    [InlineData("/wishlist", CollectionItemType.Accessory, "Name")]
    public async Task Edit_MovingTheItem_ShowsItInTheMiddle(string path, CollectionItemType kind, string nameField)
    {
        await SignInWithItemsAsync(kind);
        await App.OpenAsync(path);

        var form = await App.OpenEditFormAsync("Item 01");
        await form.FillAsync(nameField, "Item 25 bis");
        await form.SaveAsync();

        await App.Item("Item 25 bis").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Edit_MovingAnAddOn_ShowsItInTheMiddle()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        foreach (var name in Names)
            await user.AddAsync("Celeste", Items.AddOn(name) with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/wishlist");

        var form = await App.OpenDetailsAsync("Item 01");
        await form.FillAsync("Title", "Item 25 bis");
        await form.SaveAsync();

        await App.Item("Item 25 bis").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Edit_MovingAGameToAnotherGroup_ShowsItInTheMiddle()
    {
        var user = await SignInAsync();
        foreach (var name in Names)
            await user.AddAsync(Items.Game(name, "GameCube"));
        foreach (var name in Names)
            await user.AddAsync(Items.Game($"{name} HD", "Wii U"));
        await App.OpenAsync("/games");
        await App.GroupByPlatformSwitch().ClickAsync();

        var form = await App.OpenEditFormAsync("Item 01");
        await form.FillAsync("Platform", "Wii U");
        await form.SaveAsync();

        await Expect(App.GroupTitles).ToHaveTextAsync(["GameCube 39", "Wii U 41"]);
        await App.Item("Item 01").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Edit_LeavingTheItemInPlace_ShowsItInTheMiddle()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");

        var form = await App.OpenEditFormAsync("Item 20");
        await form.FillAsync("Edition", "Collector's Edition");
        await form.SaveAsync();

        await Expect(App.Item("Item 20").Subtitle).ToContainTextAsync("Collector's Edition");
        await App.Item("Item 20").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Edit_OnAPhone_ShowsTheItemInTheMiddle()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");

        var form = await App.OpenEditFormAsync("Item 01");
        await form.FillAsync("Title", "Item 25 bis");
        await form.SaveAsync();

        await App.Item("Item 25 bis").ExpectInTheMiddleAsync();
    }

    /// <summary>The app bar covers the top of the screen, and there is no room for the whole card in the middle.</summary>
    [Fact]
    public async Task Edit_OnAPhoneThatIsTurned_ShowsTheItemRightBelowTheAppBar()
    {
        await Page.SetViewportSizeAsync(844, 340);
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");

        var form = await App.OpenEditFormAsync("Item 01");
        await form.FillAsync("Title", "Item 25 bis");
        await form.SaveAsync();

        await App.Item("Item 25 bis").ExpectRightBelowAsync(Page.Locator(".mud-appbar"));
    }

    [Fact]
    public async Task Edit_SoTheItemNoLongerMatchesTheSearch_DoesNotScroll()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");
        await App.SearchField.FillAsync("Item");

        var form = await App.OpenEditFormAsync("Item 01");
        await form.FillAsync("Title", "Celeste");
        await form.SaveAsync();

        await App.ExpectGamesAsync([.. Names.Skip(1)]);
        (await ScrollPositionAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Edit_TakingTheItemOffTheWishlist_DoesNotScroll()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/wishlist");

        var form = await App.OpenEditFormAsync("Item 01");
        await form.ChooseAsync("Status", "Owned");
        await form.SaveAsync();

        await App.ExpectGamesAsync([.. Names.Skip(1)]);
        (await ScrollPositionAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Edit_Cancelled_DoesNotScroll()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Item 20");
        var before = await ScrollPositionAsync();

        await form.FillAsync("Title", "Item 01 bis");
        await form.ConfirmAsync("Cancel");

        (await ScrollPositionAsync()).Should().Be(before).And.BePositive();
    }

    [Fact]
    public async Task Add_DoesNotScroll()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);

        var form = await App.OpenAddFormAsync("/games", "Add game");
        await form.FillAsync("Title", "Item 25 bis");
        await form.FillAsync("Platform", "Wii U");
        await form.SaveAsync();

        await Expect(App.Item("Item 25 bis").Root).ToBeVisibleAsync();
        (await ScrollPositionAsync()).Should().Be(0);
    }

    /// <summary>Signs in as somebody who wishes for all <see cref="Names"/>, so they are on the wishlist as well.</summary>
    private async Task SignInWithItemsAsync(CollectionItemType kind)
    {
        var user = await SignInAsync();
        foreach (var name in Names)
            await user.WishForAsync(kind, name);
    }

    private Task<double> ScrollPositionAsync() => Page.EvaluateAsync<double>("() => window.scrollY");
}
