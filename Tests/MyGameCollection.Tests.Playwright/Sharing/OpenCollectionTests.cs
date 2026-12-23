using System.Text.RegularExpressions;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Sharing;

public sealed class OpenCollectionTests(TestEnvironment environment) : SharingTest(environment)
{
    [Fact]
    public async Task Picker_ShowsTheSamePageOfAnotherCollection()
    {
        var (owner, member) = await SignInAsMemberAsync(CollectionRole.Viewer);
        await owner.AddAsync(Items.Game("Celeste"));
        await member.AddAsync(Items.Game("Hades"));
        await App.OpenAsync("/games");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Hades"]);

        await SharedCollection.PickAsync(owner.Name);
        await Expect(App.ItemTitles).ToHaveTextAsync(["Celeste"]);

        await SharedCollection.PickAsync(SharedCollectionElement.OwnCollection);
        await Expect(App.ItemTitles).ToHaveTextAsync(["Hades"]);
        await Expect(SharedCollection.Banner).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Picker_OnAPageWithoutACollection_GoesToTheDashboard()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);
        await App.OpenAsync("/sharing");

        await SharedCollection.PickAsync(owner.Name);

        await Expect(App.Heading).ToHaveTextAsync("Dashboard");
        await Expect(SharedCollection.Banner).ToContainTextAsync(owner.Name);
    }

    [Fact]
    public async Task SharedWithMe_LinksToTheDashboardOfTheCollection()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);
        await App.OpenAsync("/sharing");

        await SharingPage.OpenCollectionAsync(owner.Name);

        await Expect(App.Heading).ToHaveTextAsync("Dashboard");
        await Expect(SharedCollection.Banner).ToContainTextAsync(owner.Name);
        await Expect(SharedCollection.Picker).ToHaveValueAsync(owner.Name);
    }

    [Fact]
    public async Task Menu_KeepsTheCollectionOpen()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);
        var key = await owner.GetCollectionKeyAsync();
        await OpenCollectionOfAsync(owner, "/");

        foreach (var menuItem in new[] { "Games", "Consoles", "Accessories", "Wishlist", "Dashboard" })
        {
            await App.Menu.GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = menuItem, Exact = true }).ClickAsync();

            await Expect(App.Heading).ToHaveTextAsync(menuItem);
            await Expect(Page).ToHaveURLAsync(new Regex($@"\?collection={key}$"));
            await Expect(SharedCollection.Banner).ToContainTextAsync(owner.Name);
        }
    }

    [Fact]
    public async Task CollectionThatIsNotShared_ShowsAWarningWithAWayBack()
    {
        var stranger = await CreateUserAsync("Bowser");
        await stranger.AddAsync(Items.Game("Celeste"));
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Nintendo Switch"));

        await ExpectNoAccessToAsync(stranger);
        await Expect(SharedCollection.Picker).ToHaveCountAsync(0);
        await SharedCollection.OpenOwnCollectionLink.ClickAsync();

        await Expect(App.Heading).ToHaveTextAsync("Dashboard");
        await Expect(new DashboardPage(Page).Stat("Consoles").Value).ToHaveTextAsync("1");
        await Expect(SharedCollection.NotSharedWarning).ToBeHiddenAsync();
    }

    [Fact]
    public async Task CollectionThatIsNoLongerShared_ShowsAWarningAfterARefresh()
    {
        var (owner, member) = await SignInAsMemberAsync(CollectionRole.Viewer);
        await owner.AddAsync(Items.Game("Celeste"));
        await OpenCollectionOfAsync(owner, "/games");
        await Expect(App.Item("Celeste").Root).ToBeVisibleAsync();

        await owner.StopSharingWithAsync(member);
        await Page.ReloadAsync();

        await Expect(SharedCollection.NotSharedWarning).ToBeVisibleAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task EditorWhoMayOnlyLookFromNowOn_CanNotDeleteWithAPageThatWasStillOpen()
    {
        var (owner, member) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste"));
        await OpenCollectionOfAsync(owner, "/games");
        await Expect(App.Item("Celeste").DeleteButton).ToBeVisibleAsync();

        await owner.ChangeRoleOfAsync(member, CollectionRole.Viewer);
        await App.Item("Celeste").DeleteButton.ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");

        await App.ExpectMessageAsync("You can look at this collection, but not change it.");
        (await owner.GetGamesAsync()).Should().ContainSingle(game => game.Title == "Celeste");
    }
}
