using MyGameCollection.Presentation.Contracts;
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
    public async Task Filters_AreBehindAButtonThatTellsHowManyAreOn()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Format = GameFormat.Digital });
        await user.AddAsync(Items.Game("Hades") with { Format = GameFormat.Physical });
        await App.OpenAsync("/games");
        await Expect(App.Toolbar.Option("Owned")).ToBeVisibleAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeHiddenAsync();
        await Expect(App.Toolbar.Field("Sort by")).ToBeHiddenAsync();

        await App.Toolbar.Button("Filters").ClickAsync();
        await App.Toolbar.ChooseAsync("Format", "Digital");

        await Expect(App.ItemTitles).ToHaveTextAsync(["Celeste"]);
        await App.Toolbar.Button("Filters (1)").ClickAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeHiddenAsync();

        // The status can be seen, so it doesn't count.
        await App.Toolbar.Option("Owned").ClickAsync();
        await Expect(App.Toolbar.Button("Filters (1)")).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData("/games", "Add game", 390)]
    [InlineData("/games", "Add game", 320)]
    [InlineData("/consoles", "Add console", 390)]
    [InlineData("/consoles", "Add console", 320)]
    [InlineData("/accessories", "Add accessory", 390)]
    [InlineData("/accessories", "Add accessory", 360)]
    [InlineData("/accessories", "Add accessory", 320)]
    public async Task Filters_AreNextToTheAddButton(string path, string addButton, int width)
    {
        await Page.SetViewportSizeAsync(width, 844);
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Console("Nintendo Switch"));
        await user.AddAsync(Items.Accessory("Joy-Con"));
        await App.OpenAsync(path);

        var filters = (await App.Toolbar.Button("Filters").BoundingBoxAsync())!;
        var add = (await App.Toolbar.Button(addButton).BoundingBoxAsync())!;

        add.Y.Should().Be(filters.Y);
        add.X.Should().BeGreaterThan(filters.X + filters.Width);
        (await App.Toolbar.Button(addButton).EvaluateAsync<bool>("button => button.scrollWidth <= button.clientWidth"))
            .Should().BeTrue("the whole name fits on the button");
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

    /// <summary>
    /// An iPhone tells that it takes over the touch, but not to the tooltip that the finger is no longer on it. The finger can
    /// be next to the button already by then, here on the title. Other browsers do tell, so the events of an iPhone are imitated.
    /// </summary>
    [Fact]
    public async Task Tooltip_Closes_WhenAFingerOnItStartsToScroll()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Notes = "From the flea market." });
        await App.OpenAsync("/games");
        var icon = App.Item("Celeste").NotesIcon;
        var tooltip = Page.GetByText("From the flea market.");
        await icon.Locator("xpath=..").DispatchEventAsync("pointerenter", new { pointerType = "touch" });
        await Expect(tooltip).ToBeVisibleAsync();

        await App.ItemTitles.DispatchEventAsync("pointercancel", new { pointerType = "touch", bubbles = true });

        await Expect(tooltip).ToBeHiddenAsync();
    }

    /// <summary>The menu closes by itself once the app knows how narrow the screen is.</summary>
    private async Task OpenWithHiddenMenuAsync()
    {
        await SignInAsync();
        await App.OpenAsync("/games");
        await Expect(Menu.Link("Consoles")).Not.ToBeInViewportAsync();
    }
}
