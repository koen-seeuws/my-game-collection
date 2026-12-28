using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accounts;

/// <summary>Every word in the name of an item starts with a capital letter, for somebody who chose that in their profile.</summary>
public sealed class CapitaliseNamesTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private ProfilePage ProfilePage => new(Page);

    [Fact]
    public async Task SwitchedOnInTheProfile_AppliesToTheFormsRightAwayAndAfterReloading()
    {
        var user = await SignInAsync();
        await App.OpenAsync("/profile");
        await Expect(ProfilePage.CapitaliseNames).Not.ToBeCheckedAsync();

        await ProfilePage.CapitaliseNames.ClickAsync();
        await App.ExpectMessageAsync("Your preferences are saved.");
        await Page.GoWithinAppAsync("/games");
        await App.Button("Add game").ClickAsync();
        var form = App.Dialog("Add game");
        await form.FillAsync("Title", "the legend  of zelda");
        await form.FillAsync("Platform", "wii u");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'The Legend  Of Zelda' added.");
        (await user.GetGameAsync("The Legend  Of Zelda")).Should().NotBeNull();
        await App.OpenAsync("/profile");
        await Expect(ProfilePage.CapitaliseNames).ToBeCheckedAsync();
    }

    [Fact]
    public async Task Switching_WhenItCantBeSaved_SaysSoAndGoesBack()
    {
        await SignInAsync();
        await App.OpenAsync("/profile");
        await Page.RouteAsync("**/api/account/preferences", route => route.AbortAsync());

        await ProfilePage.CapitaliseNames.ClickAsync();

        await Expect(Page.Locator(".mud-snackbar")).ToBeVisibleAsync();
        await Expect(ProfilePage.CapitaliseNames).Not.ToBeCheckedAsync();
    }

    [Fact]
    public async Task SwitchedOnOnAnotherDevice_AppliesToTheFormsOnceTheProfileShowsIt()
    {
        var user = await SignInAsync();
        await App.OpenAsync("/games");
        await user.CapitaliseNamesAsync();

        await Page.GoWithinAppAsync("/profile");
        await Expect(ProfilePage.CapitaliseNames).ToBeCheckedAsync();
        await Page.GoWithinAppAsync("/games");
        await App.Button("Add game").ClickAsync();
        var name = App.Dialog("Add game").Field("Title");
        await name.PressSequentiallyAsync("the legend of zelda");

        await Expect(name).ToHaveValueAsync("The Legend Of Zelda");
    }

    [Theory]
    [InlineData("/games", "Add game", "Title")]
    [InlineData("/consoles", "Add console", "System")]
    [InlineData("/accessories", "Add accessory", "Name")]
    public async Task Typing_ShowsTheCapitalsRightAway(string page, string button, string label)
    {
        var name = await OpenNameFieldAsync(page, button, label);

        await name.PressSequentiallyAsync("the legend  of zelda");

        await Expect(name).ToHaveValueAsync("The Legend  Of Zelda");
        await Expect(name).ToHaveAttributeAsync("autocapitalize", "words");
    }

    /// <summary>The cursor would jump to the end when the text changes while typing there.</summary>
    [Theory]
    [InlineData("/games", "Add game", "Title")]
    [InlineData("/consoles", "Add console", "System")]
    [InlineData("/accessories", "Add accessory", "Name")]
    public async Task Typing_InTheMiddle_ShowsTheCapitalsWhenLeavingTheField(string page, string button, string label)
    {
        var name = await OpenNameFieldAsync(page, button, label);
        await name.PressSequentiallyAsync("red box");

        for (var i = 0; i < "box".Length; i++)
            await name.PressAsync("ArrowLeft");
        await name.PressSequentiallyAsync("and blue ");
        await Expect(name).ToHaveValueAsync("Red and blue Box");

        await name.PressAsync("Tab");
        await Expect(name).ToHaveValueAsync("Red And Blue Box");
    }

    /// <summary>Like pasting from the menu of a phone does.</summary>
    [Theory]
    [InlineData("/games", "Add game", "Title")]
    [InlineData("/consoles", "Add console", "System")]
    [InlineData("/accessories", "Add accessory", "Name")]
    public async Task Inserting_InTheMiddle_WithoutAKey_KeepsTheCursorThere(string page, string button, string label)
    {
        var name = await OpenNameFieldAsync(page, button, label);
        await name.FillAsync("Red Box");
        await name.EvaluateAsync("field => field.setSelectionRange(4, 4)");

        await Page.Keyboard.InsertTextAsync("and blue ");
        await Expect(name).ToHaveValueAsync("Red and blue Box");
        await Page.Keyboard.TypeAsync("big ");
        await Expect(name).ToHaveValueAsync("Red and blue big Box");

        await name.PressAsync("Tab");
        await Expect(name).ToHaveValueAsync("Red And Blue Big Box");
    }

    [Fact]
    public async Task Typing_InTheMiddle_AndSavingWithEnter_SavesTheCapitals()
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Game("Red Box"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Red Box");
        var name = form.Field("Title");

        await name.ClickAsync();
        for (var i = 0; i < "Box".Length; i++)
            await name.PressAsync("ArrowLeft");
        await name.PressSequentiallyAsync("and blue ");
        await name.PressAsync("Enter");

        await Expect(form.Root).ToBeHiddenAsync();
        (await user.GetGameAsync("Red And Blue Box")).Should().NotBeNull();
    }

    /// <summary>
    /// The keyboard of Android replaces the word it works on again and again, instead of adding letters. Not every keyboard
    /// tells which key was pressed for it.
    /// </summary>
    [Theory]
    [InlineData("/games", "Add game", "Title")]
    [InlineData("/consoles", "Add console", "System")]
    public async Task Typing_OnAKeyboardThatWorksOnAWholeWord_RepeatsNoLetters(string page, string button, string label)
    {
        var name = await OpenNameFieldAsync(page, button, label);
        var keyboard = await Context.NewCDPSessionAsync(Page);

        foreach (var text in new[] { "r", "re", "red" })
        {
            await keyboard.SendAsync("Input.imeSetComposition", new Dictionary<string, object>
            {
                ["text"] = text, ["selectionStart"] = text.Length, ["selectionEnd"] = text.Length
            });
        }

        await Expect(name).ToHaveValueAsync("red");
        await name.BlurAsync();
        await Expect(name).ToHaveValueAsync("Red");
    }

    [Fact]
    public async Task PickingFromTheCatalog_CapitalisesTheTitleOfAGame()
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.PickFromCatalogAsync("Ghost of Tsushima");
        await Expect(form.Field("Title")).ToHaveValueAsync("Ghost Of Tsushima");
        await form.SaveAsync();

        (await user.GetGameAsync("Ghost Of Tsushima")).Should().NotBeNull();
    }

    [Theory]
    [InlineData("Ghost of Tsushima")]
    [InlineData("ghost of tsushima")]
    public async Task PickingFromTheCatalog_WhenOnlyTheCapitalsDiffer_ShowsWhatIsSaved(string title)
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Game(title));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync(title);

        await form.PickFromCatalogAsync("Ghost of Tsushima");
        await Expect(form.Field("Title")).ToHaveValueAsync("Ghost Of Tsushima");
        await form.SaveAsync();

        (await user.GetGameAsync("Ghost Of Tsushima")).Should().NotBeNull();
    }

    [Fact]
    public async Task PickingFromTheCatalog_CapitalisesTheTitleOfAnAddOn()
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Game("The Witcher 3") with { CatalogId = FakeCatalog.Witcher3 });
        await App.OpenAsync("/games");
        var details = await App.OpenDetailsAsync("The Witcher 3");
        await details.Button("Add DLC or expansion").ClickAsync();
        var form = App.Dialog("Add-on for The Witcher 3");

        await form.ChooseAsync("Pick from IGDB (3 add-ons known)", "Hearts of Stone");
        await Expect(form.Field("Title")).ToHaveValueAsync("Hearts Of Stone");
        await form.SaveAsync();

        (await user.GetGameAsync("The Witcher 3")).AddOns.Should().ContainSingle().Which.Title.Should().Be("Hearts Of Stone");
    }

    /// <summary>A console otherwise gets the name its games have as their platform, in the same spelling.</summary>
    [Theory]
    [InlineData("evercade vs", "evercade vs", "Evercade Vs")]
    [InlineData("evercade vs", "Evercade VS", "Evercade VS")]
    [InlineData("Evercade VS", "evercade vs", "Evercade VS")]
    public async Task AddConsole_ThatGamesAreFor_HasCapitals(string platform, string typed, string expected)
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Game("Pong", platform));
        var form = await OpenConsoleFormAsync();

        await form.FillAsync("System", typed);
        await form.FillAsync("Manufacturer", "Blaze");
        await form.SaveAsync();

        await App.ExpectMessageAsync($"'{expected}' added.");
        (await user.GetConsoleAsync(expected)).Should().NotBeNull();
    }

    [Fact]
    public async Task AddConsole_FromTheSuggestions_ShowsTheCapitals()
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Game("Pong", "my arcade cabinet"));
        var form = await OpenConsoleFormAsync();

        await form.Field("System").PressSequentiallyAsync("arc");
        await form.ListOption("My Arcade Cabinet").ClickAsync();

        await Expect(form.Field("System")).ToHaveValueAsync("My Arcade Cabinet");
    }

    [Fact]
    public async Task Edit_SomethingElse_KeepsTheNameAsItIs()
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Game("shadow of the colossus"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("shadow of the colossus");

        await form.Field("Title").ClickAsync();
        await form.FillAsync("Notes", "from a friend");
        await Expect(form.Field("Title")).ToHaveValueAsync("shadow of the colossus");
        await form.SaveAsync();

        (await user.GetGameAsync("shadow of the colossus")).Notes.Should().Be("from a friend");
    }

    [Fact]
    public async Task Edit_SomethingElseOfAConsole_KeepsItsNameAsItIs()
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        await user.AddAsync(Items.Console("evercade vs", "Blaze"));
        await App.OpenAsync("/consoles");
        var form = await App.OpenEditFormAsync("evercade vs");

        await form.Field("System").ClickAsync();
        await form.Field("System").PressAsync("Escape");
        await form.FillAsync("Notes", "from a friend");
        await Expect(form.Field("System")).ToHaveValueAsync("evercade vs");
        await form.SaveAsync();

        (await user.GetConsoleAsync("evercade vs")).Notes.Should().Be("from a friend");
    }

    /// <summary>It is a choice of who fills in the form, not of whose collection it is.</summary>
    [Fact]
    public async Task AddToTheCollectionOfSomebodyElse_FollowsYourOwnChoice()
    {
        var owner = await CreateUserAsync("Peach");
        await owner.CapitaliseNamesAsync();
        var member = await SignInAsync();
        await owner.ShareWithAsync(member, CollectionRole.Editor);
        var path = $"/games?collection={await owner.GetCollectionKeyAsync()}";

        var name = (await App.OpenAddFormAsync(path, "Add game")).Field("Title");
        await name.PressSequentiallyAsync("the legend  of zelda");
        await name.BlurAsync();
        await Expect(name).ToHaveValueAsync("the legend  of zelda");
        (await name.GetAttributeAsync("autocapitalize")).Should().BeNull();

        await member.CapitaliseNamesAsync();
        name = (await App.OpenAddFormAsync(path, "Add game")).Field("Title");
        await name.PressSequentiallyAsync("the legend  of zelda");
        await Expect(name).ToHaveValueAsync("The Legend  Of Zelda");
    }

    /// <summary>Opens the form to add the first console, once the page has loaded the games that name it as their platform.</summary>
    private async Task<DialogElement> OpenConsoleFormAsync()
    {
        await App.OpenAsync("/consoles");
        await Expect(Page.GetByText("No consoles yet. Plug one in!")).ToBeVisibleAsync();
        await App.Button("Add console").ClickAsync();
        return App.Dialog("Add console");
    }

    /// <summary>Opens a form as somebody who wants capitals.</summary>
    private async Task<ILocator> OpenNameFieldAsync(string page, string button, string label)
    {
        var user = await SignInAsync();
        await user.CapitaliseNamesAsync();
        var name = (await App.OpenAddFormAsync(page, button)).Field(label);
        await name.ClickAsync();
        return name;
    }
}
