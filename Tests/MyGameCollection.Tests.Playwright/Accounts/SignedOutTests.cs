using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accounts;

public sealed class SignedOutTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private SignInPage SignInPage => new(Page);

    [Theory]
    [InlineData("/")]
    [InlineData("/games")]
    [InlineData("/consoles")]
    [InlineData("/accessories")]
    [InlineData("/wishlist")]
    [InlineData("/sharing")]
    [InlineData("/profile")]
    [InlineData("/admin")]
    public async Task Page_WithoutSigningIn_AsksToSignIn(string path)
    {
        await Page.GotoAsync(path);

        await SignInPage.ExpectAskedForAsync(path);
    }

    [Fact]
    public async Task SignOut_AsksToSignInAgain()
    {
        await SignInAsync();
        await App.OpenAsync("/");
        await Expect(Page.GetByText("Your shelf is still empty")).ToBeVisibleAsync();

        await new MenuElement(Page).SignOutButton.ClickAsync();
        await Expect(SignInPage.Heading).ToBeVisibleAsync();

        await Page.GotoAsync("/games");
        await SignInPage.ExpectAskedForAsync("/games");
    }

    [Fact]
    public async Task SessionThatEnded_WhileTheAppIsOpen_AsksToSignInAndContinues()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube"));
        await App.OpenAsync("/games");
        // Shown once everything is loaded; until then the page itself would notice that the session ended.
        await Expect(Page.GetByText("No games here yet.")).ToBeVisibleAsync();

        await Context.ClearCookiesAsync();
        await new MenuElement(Page).Link("Consoles").ClickAsync();
        await SignInPage.ExpectAskedForAsync("/consoles");
        await SignInPage.SubmitAsync(user.Email, TestUser.Password);

        await Expect(App.ItemTitles).ToHaveTextAsync(["GameCube"]);
    }
}
