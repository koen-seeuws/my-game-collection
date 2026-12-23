using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Navigation;

public sealed class PhoneTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private MenuElement Menu => new(Page);

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        await Page.SetViewportSizeAsync(390, 844);
    }

    [Fact]
    public async Task Menu_IsHiddenUntilItIsOpened()
    {
        await OpenWithHiddenMenuAsync();

        await Menu.ToggleAsync();

        await Expect(Menu.Link("Consoles")).ToBeInViewportAsync();
    }

    [Fact]
    public async Task Menu_ClosesAfterChoosingAPage()
    {
        await OpenWithHiddenMenuAsync();

        await Menu.ToggleAsync();
        await Expect(Menu.Link("Consoles")).ToBeInViewportAsync();
        await Menu.Link("Consoles").ClickAsync();

        await Expect(App.Heading).ToHaveTextAsync("Consoles");
        await Expect(Menu.Link("Consoles")).Not.ToBeInViewportAsync();
    }

    [Fact]
    public async Task UserName_IsLeftOut_ButSigningOutIsPossible()
    {
        await SignInAsync();
        await App.OpenAsync("/games");

        await Expect(Menu.SignOutButton).ToBeInViewportAsync();
        await Expect(Menu.UserName).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Page_FitsTheWidthOfTheScreen()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("The Legend of Zelda: Breath of the Wild") with { Edition = "Collector's Edition" });

        await App.OpenAsync("/games");

        await Expect(App.Item("The Legend of Zelda: Breath of the Wild").Root).ToBeInViewportAsync(new() { Ratio = 0.5f });
        (await Page.EvaluateAsync<int>("document.documentElement.scrollWidth")).Should().BeLessThanOrEqualTo(390);
    }

    /// <summary>The menu closes by itself once the app knows how narrow the screen is.</summary>
    private async Task OpenWithHiddenMenuAsync()
    {
        await SignInAsync();
        await App.OpenAsync("/games");
        await Expect(Menu.Link("Consoles")).Not.ToBeInViewportAsync();
    }
}
