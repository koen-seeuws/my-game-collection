using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.AddOns;

public sealed class AddAddOnTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private GameAddOnsElement AddOns => new(App.Dialog("Celeste"));

    [Fact]
    public async Task Details_OfAGameWithoutAddOns_SaySo()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        await App.OpenDetailsAsync("Celeste");

        await Expect(AddOns.Root.GetByText("No DLC or expansions for this game yet.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task AddAddOn_WithOnlyATitle_IsADigitalDlc()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);

        await form.FillAsync("Title", "Farewell");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Farewell' added.");
        await Expect(AddOns.Titles).ToHaveTextAsync(["Farewell"]);
        await Expect(AddOns.Tags("Farewell")).ToHaveTextAsync(["DLC", "Digital"]);
    }

    [Fact]
    public async Task AddAddOn_WithEverythingFilledIn_KeepsEverything()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);
        var today = DateOnly.FromDateTime(DateTime.Today);

        await form.FillAsync("Title", "Farewell");
        await form.ChooseAsync("Type", "Expansion");
        await form.FillAsync("Release year", "2019");
        await form.ChooseAsync("Month", "September");
        await form.FillAsync("Day", "9");
        await form.Option("Physical").ClickAsync();
        await form.ChooseAsync("Completeness", "Sealed");
        await form.ChooseAsync("Condition", "Mint");
        await form.PickDayAsync("Purchase date", today.Day);
        await form.FillAsync("Price paid", "14.5");
        await form.Option("New").ClickAsync();
        await form.FillAsync("Notes", "The last chapter.");
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).AddOns.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Title = "Farewell",
            Type = AddOnType.Expansion,
            ReleaseDate = new ReleaseDateDto(2019, 9, 9),
            Format = GameFormat.Physical,
            Completeness = Completeness.Sealed,
            Condition = ItemCondition.Mint,
            Status = CollectionStatus.Owned,
            PurchaseDate = today,
            PurchasePrice = 14.5m,
            PurchaseOrigin = PurchaseOrigin.New,
            Notes = "The last chapter."
        });
    }

    [Fact]
    public async Task AddAddOn_WithoutTitle_SaysWhatIsMissing()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);

        await form.Button("Save").ClickAsync();

        await Expect(form.Root.GetByText("The Title field is required.")).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).AddOns.Should().BeEmpty();
    }

    [Fact]
    public async Task AddAddOn_WithAnInvalidThumbnailUrl_SaysWhatIsExpected()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);

        await form.FillAsync("Title", "Farewell");
        await form.FillAsync("Thumbnail URL", "farewell.png");
        await form.Button("Save").ClickAsync();

        await Expect(form.Root.GetByText("Enter a full http(s) URL.")).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).AddOns.Should().BeEmpty();
    }

    [Fact]
    public async Task AddAddOn_FromASubscription_AsksWhenItWasClaimedButNoPrice()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);
        await Expect(form.Field("Price paid")).ToBeVisibleAsync();

        await form.Option("Subscription").ClickAsync();

        await Expect(form.Field("Claimed on")).ToBeVisibleAsync();
        await Expect(form.Field("Price paid")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task AddAddOn_Cancelled_AddsNothing()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);

        await form.FillAsync("Title", "Farewell");
        await form.ConfirmAsync("Cancel");

        await Expect(AddOns.Root.GetByText("No DLC or expansions for this game yet.")).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).AddOns.Should().BeEmpty();
    }

    [Fact]
    public async Task AddAddOn_CountsItOnTheCardOfTheGame()
    {
        var user = await SignInAsync();
        var form = await OpenFormAsync(user);

        await form.FillAsync("Title", "Farewell");
        await form.SaveAsync();
        await App.Dialog("Celeste").ConfirmAsync("Close");

        await Expect(App.Item("Celeste").Tags).ToHaveTextAsync(["1 add-on"]);
    }

    /// <summary>Adds a game, and opens the form for its first add-on.</summary>
    private async Task<DialogElement> OpenFormAsync(TestUser user)
    {
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        await App.OpenDetailsAsync("Celeste");
        await AddOns.AddButton.ClickAsync();
        return App.Dialog("Add-on for Celeste");
    }
}
