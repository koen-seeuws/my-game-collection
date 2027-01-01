using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Navigation;

public sealed class PinFiltersTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Filters_ScrollAlongWithThePage()
    {
        await OpenGamesAsync();
        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "false");

        await ScrollToAsync(900);

        await Expect(App.Toolbar.Root).Not.ToBeInViewportAsync();
    }

    [Theory]
    [InlineData(1400, 1000)]
    [InlineData(820, 1100)]
    [InlineData(390, 844)]
    [InlineData(844, 390)]
    [InlineData(568, 320)]
    public async Task PinnedFilters_StayBelowTheAppBar_WithSomeSpace(int width, int height)
    {
        await Page.SetViewportSizeAsync(width, height);
        await OpenGamesAsync();

        await App.PinButton.ClickAsync();
        await ScrollToAsync(900);

        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(App.Toolbar.Root).ToBeInViewportAsync(new() { Ratio = 1 });
        var appBar = await BoxAsync(Page.Locator(".mud-appbar"));
        var toolbar = await BoxAsync(App.Toolbar.Root);
        var space = toolbar.Y - appBar.Y - appBar.Height;
        space.Should().BeInRange(8, 16);

        // The cards don't show in between.
        var inBetween = await Page.EvaluateAsync<string>("([x, y]) => document.elementFromPoint(x, y).className",
            new[] { toolbar.X + 40, toolbar.Y - space / 2 });
        inBetween.Should().Be("item-toolbar-gap");

        // Can only be clicked when the cards pass behind it.
        await App.PinButton.ClickAsync();
        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "false");
        await Expect(App.Toolbar.Root).Not.ToBeInViewportAsync();
    }

    [Fact]
    public async Task Pin_IsRememberedForAllPages()
    {
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();

        await Page.ReloadAsync();
        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "true");

        await Page.GoWithinAppAsync("/consoles");
        await Expect(App.Heading).ToHaveTextAsync("Consoles");
        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "true");

        await Page.GoWithinAppAsync("/accessories");
        await Expect(App.Heading).ToHaveTextAsync("Accessories");
        await App.PinButton.ClickAsync();
        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "false");

        await App.OpenAsync("/games");
        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "false");
    }

    [Fact]
    public async Task Pin_StillWorks_WhenTheBrowserKeepsNothing()
    {
        await Page.AddInitScriptAsync("Object.defineProperty(window, 'localStorage', { get() { throw new DOMException('Not allowed', 'SecurityError'); } });");
        await OpenGamesAsync();

        await App.PinButton.ClickAsync();
        await ScrollToAsync(900);

        await Expect(App.PinButton).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(App.Toolbar.Root).ToBeInViewportAsync(new() { Ratio = 1 });
    }

    [Fact]
    public async Task ListOfAFilter_StaysBelowIt_WhilePinned()
    {
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await ScrollToAsync(900);

        await App.Toolbar.Field("Format").ClickAsync();
        await ExpectListBelowAsync("Format");

        await ScrollToAsync(1200);
        await ExpectListBelowAsync("Format");

        await App.Toolbar.ListOption("Digital").ClickAsync();
        await Expect(Page.GetByText("No games match your filters.")).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData(1400, 1000)]
    [InlineData(620, 900)]
    public async Task Card_ThatGetsTheFocus_IsNotBehindPinnedFilters(int width, int height)
    {
        await Page.SetViewportSizeAsync(width, height);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        var button = App.Item("Game 07").OpenButton;

        // Right behind the filters, where the browser takes it to be in sight.
        await ScrollToAsync((int)(await BoxAsync(button)).Y - 120);
        await button.FocusAsync();

        var toolbar = await BoxAsync(App.Toolbar.Root);
        (await BoxAsync(button)).Y.Should().BeGreaterThan(toolbar.Y + toolbar.Height);
    }

    [Fact]
    public async Task ClearFilters_ThatGetsTheFocus_IsNotBehindPinnedFilters()
    {
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await App.SearchField.FillAsync("Game");
        var button = App.Button("Clear filters");

        await ScrollToAsync((int)(await BoxAsync(button)).Y - 120);
        await button.FocusAsync();

        var toolbar = await BoxAsync(App.Toolbar.Root);
        (await BoxAsync(button)).Y.Should().BeGreaterThan(toolbar.Y + toolbar.Height);
    }

    [Fact]
    public async Task OtherCards_StartRightBelowPinnedFilters_AlsoFromFarDownThePage()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();

        await ScrollToAsync(3000);
        await App.SearchField.FillAsync("Game 1");
        await ExpectRightBelowFiltersAsync("Game 10");

        await ScrollToAsync(1000);
        await App.SearchField.FillAsync("Game");
        await ExpectRightBelowFiltersAsync("Game 01");

        await ScrollToAsync(3000);
        await App.Toolbar.Button("Filters").ClickAsync();
        await App.SortByAsync("Release date");
        await App.Toolbar.Button("Filters").ClickAsync();
        await ExpectRightBelowFiltersAsync("Game 01");
    }

    [Fact]
    public async Task OnAPhone_PinnedFilters_AreBehindAButtonThatTellsHowManyAreOn()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await OpenGamesAsync();
        await Expect(App.Toolbar.Option("Owned")).ToBeVisibleAsync();

        await App.PinButton.ClickAsync();
        await Expect(App.SearchField).ToBeVisibleAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeHiddenAsync();
        await Expect(App.Toolbar.Option("Owned")).ToBeHiddenAsync();
        await Expect(App.Toolbar.Button("Filters")).ToHaveTextAsync("");
        await Expect(App.FilterCount).ToHaveCountAsync(0);
        (await BoxAsync(App.Toolbar.Button("Filters"))).Width.Should().BeLessThan(48);
        (await BoxAsync(App.Toolbar.Root)).Height.Should().BeLessThan(80);

        await App.Toolbar.Button("Filters").ClickAsync();
        await App.Toolbar.Option("Owned").ClickAsync();
        await App.Toolbar.ChooseAsync("Format", "Physical");

        await Expect(App.FilterCount).ToHaveTextAsync("2");
        await App.Toolbar.Button("Filters (2)").ClickAsync();
        await Expect(App.Toolbar.Option("Owned")).ToBeHiddenAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeHiddenAsync();

        // The status can be seen again, so it no longer counts.
        await App.PinButton.ClickAsync();
        await Expect(App.Toolbar.Option("Owned")).ToBeVisibleAsync();
        await App.Toolbar.Button("Filters (1)").ClickAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeVisibleAsync();

        // Pinned again, they don't cover the cards at once.
        await App.PinButton.ClickAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task OnAPhone_TheButton_CountsAllFiltersOfGames()
    {
        await Page.SetViewportSizeAsync(390, 844);
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Genres = ["Platform"] });
        await App.OpenAsync("/games");
        await App.PinButton.ClickAsync();
        await App.Toolbar.Button("Filters").ClickAsync();

        await App.Toolbar.Option("Owned").ClickAsync();
        await App.Toolbar.ChooseAsync("Format", "Physical");
        await App.Toolbar.ChooseAsync("Genre", "Platform");
        await App.Toolbar.ChooseAsync("Players", "Couch co-op");
        await App.Toolbar.ChooseAsync("Play status", "Playing");
        await App.SortByAsync("Release date");

        await Expect(App.Toolbar.Button("Filters (5)")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task OnAPhone_TheButton_CountsAllFiltersOfConsolesAndAccessories()
    {
        await Page.SetViewportSizeAsync(390, 844);
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("Joy-Con") with { Platform = "Nintendo Switch" });
        await App.OpenAsync("/accessories");
        await App.PinButton.ClickAsync();
        await App.Toolbar.Button("Filters").ClickAsync();

        await App.Toolbar.Option("Owned").ClickAsync();
        await App.Toolbar.ChooseAsync("Type", "Controller");
        await App.Toolbar.ChooseAsync("Works with", "Nintendo Switch");
        await Expect(App.Toolbar.Button("Filters (3)")).ToBeVisibleAsync();

        await Page.GoWithinAppAsync("/consoles");
        await App.Toolbar.Button("Filters").ClickAsync();
        await App.Toolbar.Option("Wishlist").ClickAsync();
        await Expect(App.Toolbar.Button("Filters (1)")).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData(390, 500, 900)]
    [InlineData(844, 390, 900)]
    [InlineData(568, 320, 900)]
    [InlineData(390, 500, 0)]
    [InlineData(844, 390, 0)]
    [InlineData(568, 320, 0)]
    public async Task OnASmallScreen_OpenFilters_FitAndCanAllBeReached(int width, int height, int scrollTo)
    {
        await Page.SetViewportSizeAsync(width, height);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await ScrollToAsync(scrollTo);

        await App.Toolbar.Button("Filters").ClickAsync();

        await Expect(App.Toolbar.Root).ToBeInViewportAsync(new() { Ratio = 1 });
        await App.GroupByPlatformSwitch().ClickAsync();
        await Expect(App.GroupByPlatformSwitch()).ToBeCheckedAsync();
    }

    [Theory]
    [InlineData(320, 640)]
    [InlineData(390, 844)]
    [InlineData(844, 390)]
    [InlineData(568, 320)]
    public async Task OnASmallScreen_AnItemCanBeAdded_FromPinnedFilters(int width, int height)
    {
        await Page.SetViewportSizeAsync(width, height);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await App.Toolbar.Button("Filters").ClickAsync();
        await App.Toolbar.Option("Owned").ClickAsync();
        await App.Toolbar.Button("Filters (1)").ClickAsync();
        await ScrollToAsync(900);

        // All on one row, also with a filter on.
        await Expect(App.Toolbar.Button("Add game")).ToBeInViewportAsync(new() { Ratio = 1 });
        (await BoxAsync(App.Toolbar.Root)).Height.Should().BeLessThan(80);

        await App.Toolbar.Button("Add game").ClickAsync();
        await Expect(App.Dialog("Add game").Root).ToBeVisibleAsync();
    }

    /// <summary>They would cover the item once it is closed again.</summary>
    [Fact]
    public async Task OnAPhone_PinnedFilters_CloseWhenAnItemIsOpened()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await ScrollToAsync(900);
        await App.Toolbar.Button("Filters").ClickAsync();
        await Expect(App.Toolbar.Field("Format")).ToBeVisibleAsync();

        await App.OpenDetailsAsync("Game 12");

        await Expect(App.Toolbar.Field("Format")).ToBeHiddenAsync();
        await Expect(App.SearchField).ToBeVisibleAsync();
    }

    [Fact]
    public async Task OnAPhone_TheKeyboard_GoesFromTheButtonToWhatItOpens()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await App.Toolbar.Button("Filters").ClickAsync();

        await Page.Keyboard.PressAsync("Tab");
        await Expect(App.PinButton).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Tab");
        await Expect(App.Toolbar.Option("All")).ToBeFocusedAsync();
    }

    [Fact]
    public async Task OnAPhone_TheMenu_OpensOverPinnedFilters()
    {
        var menu = new MenuElement(Page);
        await Page.SetViewportSizeAsync(390, 844);
        await OpenGamesAsync();
        await App.PinButton.ClickAsync();
        await ScrollToAsync(900);

        await menu.ToggleAsync();
        await menu.Link("Dashboard").ClickAsync();

        await Expect(App.Heading).ToHaveTextAsync("Dashboard");
    }

    /// <summary>Opens the page of somebody with enough games to scroll through.</summary>
    private async Task OpenGamesAsync()
    {
        var user = await SignInAsync();
        for (var number = 1; number <= 24; number++)
            await user.AddAsync(Items.Game($"Game {number:00}"));

        await App.OpenAsync("/games");
        await Expect(App.ItemTitles).ToHaveCountAsync(24);
    }

    private Task ScrollToAsync(int top) => Page.EvaluateAsync("top => window.scrollTo(0, top)", top);

    private async Task ExpectListBelowAsync(string filter)
    {
        await Expect(App.Toolbar.ListOptions.First).ToBeInViewportAsync(new() { Ratio = 1 });
        var field = await BoxAsync(App.Toolbar.Field(filter));
        var option = await BoxAsync(App.Toolbar.ListOptions.First);
        option.Y.Should().BeInRange(field.Y + field.Height - 1, field.Y + field.Height + 30);
        option.X.Should().BeInRange(field.X - 30, field.X + 30);
    }

    /// <summary>How many games are found can still be in between.</summary>
    private async Task ExpectRightBelowFiltersAsync(string item)
    {
        await Expect(App.Item(item).Root).ToBeInViewportAsync(new() { Ratio = 1 });
        var toolbar = await BoxAsync(App.Toolbar.Root);
        (await BoxAsync(App.Item(item).Root)).Y.Should().BeInRange(toolbar.Y + toolbar.Height, toolbar.Y + toolbar.Height + 70);
    }

    private static async Task<LocatorBoundingBoxResult> BoxAsync(ILocator element) =>
        await element.BoundingBoxAsync() ?? throw new InvalidOperationException("It is not on the page.");
}
