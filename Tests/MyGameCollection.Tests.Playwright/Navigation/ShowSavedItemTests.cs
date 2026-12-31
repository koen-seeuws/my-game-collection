using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;
using MyGameCollection.Tests.Playwright.Wishlist;

namespace MyGameCollection.Tests.Playwright.Navigation;

/// <summary>After an item is added or edited, the page shows it in the middle of the screen, wherever its card is.</summary>
public sealed class ShowSavedItemTests(TestEnvironment environment) : PlaywrightTest(environment)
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

    [Theory]
    [InlineData("/games", "Add game", "Add game", CollectionItemType.Game)]
    [InlineData("/consoles", "Add console", "Add console", CollectionItemType.Console)]
    [InlineData("/accessories", "Add accessory", "Add accessory", CollectionItemType.Accessory)]
    [InlineData("/wishlist", "Wish for a game", "Add game to wishlist", CollectionItemType.Game)]
    [InlineData("/wishlist", "Wish for a console", "Add console to wishlist", CollectionItemType.Console)]
    [InlineData("/wishlist", "Wish for an accessory", "Add accessory to wishlist", CollectionItemType.Accessory)]
    public async Task Add_ShowsTheItemInTheMiddle(string path, string button, string title, CollectionItemType kind)
    {
        await SignInWithItemsAsync(kind);
        await App.OpenAsync(path);

        await App.Button(button).ClickAsync();
        await FillInAsync(App.Dialog(title), kind, "Item 25 bis");
        await App.Dialog(title).SaveAsync();

        await App.Item("Item 25 bis").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Add_OnAPhone_ShowsTheItemInTheMiddle()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await SignInWithItemsAsync(CollectionItemType.Game);

        var form = await App.OpenAddFormAsync("/games", "Add game");
        await FillInAsync(form, CollectionItemType.Game, "Item 25 bis");
        await form.SaveAsync();

        await App.Item("Item 25 bis").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Duplicate_ShowsTheCopyInTheMiddle()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");

        var form = await App.OpenDuplicateFormAsync("Item 01", "game");
        await form.FillAsync("Title", "Item 25 bis");
        await form.SaveAsync();

        await App.Item("Item 25 bis").ExpectInTheMiddleAsync();
    }

    [Fact]
    public async Task Add_AnItemThatDoesNotMatchTheSearch_DoesNotScroll()
    {
        await SignInWithItemsAsync(CollectionItemType.Game);
        await App.OpenAsync("/games");
        await App.SearchField.FillAsync("Item");

        await App.Button("Add game").ClickAsync();
        await FillInAsync(App.Dialog("Add game"), CollectionItemType.Game, "Celeste");
        await App.Dialog("Add game").SaveAsync();

        await App.ExpectMessageAsync("'Celeste' added.");
        await App.ExpectGamesAsync([.. Names]);
        (await ScrollPositionAsync()).Should().Be(0);
    }

    /// <summary>Fills in what a new item can't do without.</summary>
    private static async Task FillInAsync(DialogElement form, CollectionItemType kind, string name)
    {
        switch (kind)
        {
            case CollectionItemType.Game:
                await form.FillAsync("Title", name);
                await form.FillAsync("Platform", "Wii U");
                break;
            case CollectionItemType.Console:
                await form.FillAsync("System", name);
                await form.FillAsync("Manufacturer", "Nintendo");
                break;
            default:
                await form.FillAsync("Name", name);
                break;
        }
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
