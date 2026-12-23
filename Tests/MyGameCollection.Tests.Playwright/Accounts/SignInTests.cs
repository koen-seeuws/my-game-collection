using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accounts;

public sealed class SignInTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private const string WrongPassword = "wrong horse battery";

    private SignInPage SignInPage => new(Page);

    [Fact]
    public async Task SignIn_WithTheRightPassword_OpensTheDashboard()
    {
        var user = await CreateUserAsync("Mario");
        await SignInPage.OpenAsync();
        await Expect(Page).ToHaveTitleAsync("Sign in · My Game Collection");

        await SignInPage.SubmitAsync(user.Email, TestUser.Password);

        await Expect(App.Heading).ToHaveTextAsync("Dashboard");
        await Expect(new MenuElement(Page).UserName).ToHaveTextAsync(user.Name);
    }

    [Fact]
    public async Task SignIn_WithAWrongPassword_IsRefused()
    {
        var user = await CreateUserAsync("Mario");
        await SignInPage.OpenAsync();

        await SignInPage.SubmitAsync(user.Email, WrongPassword);

        await Expect(SignInPage.Error).ToHaveTextAsync("Invalid sign-in attempt.");
    }

    /// <summary>The message is the same as for a wrong password, so nobody can find out who has an account.</summary>
    [Fact]
    public async Task SignIn_WithAnUnknownEmail_IsRefusedWithTheSameMessage()
    {
        await SignInPage.OpenAsync();

        await SignInPage.SubmitAsync("nobody@example.com", TestUser.Password);

        await Expect(SignInPage.Error).ToHaveTextAsync("Invalid sign-in attempt.");
    }

    [Fact]
    public async Task SignIn_WithoutEmailAndPassword_SaysWhatIsMissing()
    {
        await SignInPage.OpenAsync();

        await SignInPage.SubmitAsync("", "");

        await Expect(SignInPage.Form.Root.GetByText("Enter your email address.")).ToBeVisibleAsync();
        await Expect(SignInPage.Form.Root.GetByText("Enter your password.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task SignIn_AfterFiveWrongPasswords_IsRefusedEvenWithTheRightOne()
    {
        var user = await CreateUserAsync("Mario");
        for (var attempt = 1; attempt <= 4; attempt++)
            await TryAsync(WrongPassword, "Invalid sign-in attempt.");
        await TryAsync(WrongPassword, "Too many failed attempts. Try again in a few minutes.");

        await TryAsync(TestUser.Password, "Too many failed attempts. Try again in a few minutes.");

        // Opens the page again every time: the message of the previous attempt has to be gone.
        async Task TryAsync(string password, string expectedError)
        {
            await SignInPage.OpenAsync();
            await SignInPage.SubmitAsync(user.Email, password);
            await Expect(SignInPage.Error).ToHaveTextAsync(expectedError);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SignIn_IsOnlyRememberedAfterClosingTheBrowser_WhenAskedTo(bool keepSignedIn)
    {
        var user = await CreateUserAsync("Mario");
        await SignInPage.OpenAsync();

        await SignInPage.Form.Option("Keep me signed in").SetCheckedAsync(keepSignedIn);
        await SignInPage.SubmitAsync(user.Email, TestUser.Password);
        await Expect(App.Heading).ToHaveTextAsync("Dashboard");

        // A cookie without an expiry date is gone once the browser closes.
        const float untilTheBrowserCloses = -1;
        var cookie = (await Context.CookiesAsync()).Single(c => c.Name == user.LoginCookie.Name);
        (cookie.Expires != untilTheBrowserCloses).Should().Be(keepSignedIn);
    }

    [Fact]
    public async Task SignIn_WhenAPageAskedForIt_GoesBackToThatPage()
    {
        var user = await CreateUserAsync("Mario");
        await Page.GotoAsync("/consoles");

        await SignInPage.SubmitAsync(user.Email, TestUser.Password);

        await Expect(App.Heading).ToHaveTextAsync("Consoles");
        await Expect(Page).ToHaveURLAsync("/consoles");
    }

    [Theory]
    [InlineData("https://evil.example.com/")]
    [InlineData("//evil.example.com/")]
    [InlineData(@"/\evil.example.com/")]
    public async Task SignIn_WithALinkToAnotherSite_StaysInTheApp(string returnUrl)
    {
        var user = await CreateUserAsync("Mario");
        await SignInPage.OpenAsync(returnUrl);

        await SignInPage.SubmitAsync(user.Email, TestUser.Password);

        await Expect(App.Heading).ToHaveTextAsync("Dashboard");
        await Expect(Page).ToHaveURLAsync("/");
    }

    [Fact]
    public async Task SignInPage_WhenAlreadySignedIn_GoesStraightToTheApp()
    {
        await SignInAsync();

        await SignInPage.OpenAsync(returnUrl: "/wishlist");

        await Expect(App.Heading).ToHaveTextAsync("Wishlist");
    }
}
