using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Navigation;

public sealed class MenuTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private MenuElement Menu => new(Page);

    [Theory]
    [InlineData("Dashboard", "/", "My Game Collection")]
    [InlineData("Games", "/games", "Games · My Game Collection")]
    [InlineData("Consoles", "/consoles", "Consoles · My Game Collection")]
    [InlineData("Accessories", "/accessories", "Accessories · My Game Collection")]
    [InlineData("Wishlist", "/wishlist", "Wishlist · My Game Collection")]
    [InlineData("Sharing", "/sharing", "Sharing · My Game Collection")]
    [InlineData("Profile", "/profile", "Profile · My Game Collection")]
    [InlineData("Admin", "/admin", "Admin · My Game Collection")]
    public async Task Menu_OpensThePageAndMarksIt(string name, string path, string title)
    {
        await SignInAsync(isAdmin: true);
        // A page that is not in the menu, so nothing is marked yet.
        await App.OpenAsync("/not-found");
        await Expect(Menu.Link(name)).ToBeVisibleAsync();
        await Expect(Menu.ActiveLinks).ToHaveCountAsync(0);

        await Menu.Link(name).ClickAsync();

        await Expect(App.Heading).ToHaveTextAsync(name);
        await Expect(Page).ToHaveURLAsync(path);
        await Expect(Page).ToHaveTitleAsync(title);
        await Expect(Menu.ActiveLinks).ToHaveTextAsync([name]);
    }

    [Fact]
    public async Task BackButton_GoesToThePreviousPage()
    {
        await SignInAsync();
        await App.OpenAsync("/games");
        await Menu.Link("Consoles").ClickAsync();
        await Expect(App.Heading).ToHaveTextAsync("Consoles");

        await Page.GoBackAsync();

        await Expect(App.Heading).ToHaveTextAsync("Games");
        await Expect(Menu.ActiveLinks).ToHaveTextAsync(["Games"]);
    }

    [Fact]
    public async Task ToggleNavigation_HidesTheMenuAndShowsItAgain()
    {
        await SignInAsync();
        await App.OpenAsync("/games");
        await Expect(Menu.Link("Games")).ToBeInViewportAsync();

        await Menu.ToggleAsync();
        await Expect(Menu.Link("Games")).Not.ToBeInViewportAsync();

        await Menu.ToggleAsync();
        await Expect(Menu.Link("Games")).ToBeInViewportAsync();
    }

    [Fact]
    public async Task UnknownAddress_WithinTheApp_ShowsTheNotFoundPage()
    {
        await SignInAsync();
        await App.OpenAsync("/games");

        await Page.GoWithinAppAsync("/nothing-here");

        await Expect(App.Heading).ToHaveTextAsync("Not found");
        await Expect(Page.GetByText("Sorry, the content you are looking for does not exist.")).ToBeVisibleAsync();
        await Expect(Page).ToHaveTitleAsync("Not found");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UnknownAddress_OpenedDirectly_ShowsTheNotFoundPage(bool signedIn)
    {
        if (signedIn)
            await SignInAsync();

        var response = await Page.GotoAsync("/nothing-here");

        response!.Status.Should().Be(404);
        await Expect(App.Heading).ToHaveTextAsync("Not found");
        await Expect(Page).ToHaveURLAsync("/nothing-here");
    }

    [Fact]
    public async Task UnknownAddress_OfTheApi_RepliesWithoutAPage()
    {
        await SignInAsync();

        var response = await Context.APIRequest.GetAsync("/api/nothing-here");

        response.Status.Should().Be(404);
        (await response.TextAsync()).Should().NotContain("<html");
    }
}
