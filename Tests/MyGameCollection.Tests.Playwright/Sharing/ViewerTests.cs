using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Sharing;

/// <summary>What somebody sees who can only look at a collection. <see cref="EditorTests"/> checks that an editor sees the rest.</summary>
public sealed class ViewerTests(TestEnvironment environment) : SharingTest(environment)
{
    [Fact]
    public async Task Viewer_IsToldWhoseCollectionItIs()
    {
        var owner = await OpenAsViewerAsync("/games");

        await Expect(SharedCollection.Banner).ToHaveTextAsync(
            $"This is the collection of {owner.Name}. You can look, but not change anything.");
    }

    [Theory]
    [InlineData("/games", "Celeste")]
    [InlineData("/consoles", "Nintendo Switch")]
    [InlineData("/accessories", "Pro Controller")]
    public async Task Viewer_SeesNoPricesAndNotes(string path, string item)
    {
        await OpenAsViewerAsync(path);

        await Expect(App.Item(item).OpenButton).ToBeVisibleAsync();
        await Expect(App.Item(item).Price).ToHaveCountAsync(0);
        await Expect(App.Item(item).NotesIcon).ToHaveCountAsync(0);
    }

    [Theory]
    [InlineData("/games", "Celeste")]
    [InlineData("/consoles", "Nintendo Switch")]
    [InlineData("/accessories", "Pro Controller")]
    public async Task Viewer_OpeningAnItem_SeesNoPriceAndNotesAndCanNotEditOrDelete(string path, string item)
    {
        await OpenAsViewerAsync(path);

        var details = await App.OpenDetailsAsync(item);

        await Expect(details.Detail("Condition")).ToHaveTextAsync("Good");
        await Expect(details.Detail("Added on")).ToBeVisibleAsync();
        await Expect(details.Button("Close")).ToBeVisibleAsync();
        await Expect(details.Detail("Price paid")).ToHaveCountAsync(0);
        await Expect(details.Root).Not.ToContainTextAsync("From the flea market.");
        await Expect(details.Button("Edit")).ToHaveCountAsync(0);
        await Expect(details.Button("Delete")).ToHaveCountAsync(0);
    }

    [Theory]
    [InlineData("/games", "Celeste", "Add game")]
    [InlineData("/consoles", "Nintendo Switch", "Add console")]
    [InlineData("/accessories", "Pro Controller", "Add accessory")]
    public async Task Viewer_CanNotAdd(string path, string item, string addButton)
    {
        await OpenAsViewerAsync(path);

        await Expect(App.Item(item).OpenButton).ToBeVisibleAsync();
        await Expect(App.Button(addButton)).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Viewer_CanNotAdd_FromPinnedFiltersOnAPhone()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await OpenAsViewerAsync("/games");

        await App.PinButton.ClickAsync();

        await Expect(App.Toolbar.Button("Filters")).ToBeVisibleAsync();
        await Expect(App.Button("Add game")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Viewer_OnTheWishlist_CanOnlyLook()
    {
        await OpenAsViewerAsync("/wishlist");

        await Expect(App.Item("Hades").OpenButton).ToBeVisibleAsync();
        await Expect(App.Item("Hades").GotItButton).ToHaveCountAsync(0);
        foreach (var button in new[] { "Wish for a game", "Wish for a console", "Wish for an accessory" })
            await Expect(App.Button(button)).ToHaveCountAsync(0);

        var details = await App.OpenDetailsAsync("Hades");
        await Expect(details.Button("Close")).ToBeVisibleAsync();
        await Expect(details.Button("Edit")).ToHaveCountAsync(0);
        await Expect(details.Button("Delete")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Viewer_SeesAddOnsWithoutTheirPrice()
    {
        await OpenAsViewerAsync("/games");

        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Root.GetByRole(AriaRole.Listitem)).ToContainTextAsync("Farewell");
        await Expect(details.Root).Not.ToContainTextAsync("€");
        await Expect(details.Button("Add DLC or expansion")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Viewer_SeesTheDashboardWithoutTotalSpent()
    {
        await OpenAsViewerAsync("/");

        var dashboard = new DashboardPage(Page);
        await Expect(dashboard.Stat("Games").Value).ToHaveTextAsync("1");
        await Expect(dashboard.Stat("Total spent").Root).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Viewer_OfAnEmptyCollection_IsNotAskedToAddSomething()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);

        await OpenCollectionOfAsync(owner, "/");

        await Expect(Page.GetByText("This shelf is still empty")).ToBeVisibleAsync();
        await Expect(App.Button("Add a game")).ToHaveCountAsync(0);
        await Expect(App.Button("Add a console")).ToHaveCountAsync(0);
    }

    [Theory]
    [InlineData("/games", "No games here yet.")]
    [InlineData("/consoles", "No consoles yet.")]
    [InlineData("/accessories", "No accessories yet.")]
    public async Task Viewer_OfAnEmptyPage_IsNotAskedToAddSomething(string path, string text)
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);

        await OpenCollectionOfAsync(owner, path);

        await Expect(Page.GetByText(text, new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    /// <summary>Opens a page of a collection with something of everything.</summary>
    /// <returns>The owner of the collection.</returns>
    private async Task<TestUser> OpenAsViewerAsync(string path)
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);
        await owner.AddAsync(Items.Game("Celeste") with { PurchasePrice = 39.95m, Notes = "From the flea market." });
        await owner.AddAsync("Celeste", Items.AddOn("Farewell") with { PurchasePrice = 5 });
        await owner.AddAsync(Items.Game("Hades") with { Status = CollectionStatus.Wishlist });
        await owner.AddAsync(Items.Console("Nintendo Switch") with { PurchasePrice = 250, Notes = "From the flea market." });
        await owner.AddAsync(Items.Accessory("Pro Controller") with { PurchasePrice = 60, Notes = "From the flea market." });
        await OpenCollectionOfAsync(owner, path);
        return owner;
    }
}
