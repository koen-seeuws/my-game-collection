using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Consoles;

public sealed class AddConsoleTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task AddConsole_WithSystemAndManufacturer_AppearsInTheCollection()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("System", "Vectrex");
        await dialog.FillAsync("Manufacturer", "GCE");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Vectrex' added.");
        await Expect(App.Item("Vectrex").Subtitle).ToHaveTextAsync("GCE");
    }

    [Fact]
    public async Task AddConsole_WithEverythingFilledIn_KeepsEverything()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync();
        var firstOfTheMonth = DateOnly.FromDateTime(DateTime.Today.AddDays(1 - DateTime.Today.Day));

        await dialog.FillAsync("System", "PlayStation 2");
        await dialog.FillAsync("Manufacturer", "Sony Computer Entertainment");
        await dialog.FillAsync("Model / revision", "SCPH-77004");
        await dialog.FillAsync("Colour / edition", "Satin Silver");
        await dialog.FillAsync("Release year", "2004");
        await dialog.ChooseAsync("Month", "October");
        await dialog.FillAsync("Day", "29");
        await dialog.ChooseAsync("Region", "NTSC-J");
        await dialog.ChooseAsync("Completeness", "Complete in box");
        await dialog.ChooseAsync("Condition", "Very good");
        await dialog.PickDayAsync("Purchase date", 1);
        await dialog.FillAsync("Price paid", "79.5");
        await dialog.Option("Secondhand").ClickAsync();
        await dialog.FillAsync("Notes", "The tray sticks.");
        await dialog.SaveAsync();

        (await user.GetConsoleAsync("PlayStation 2")).Should().BeEquivalentTo(new
        {
            Manufacturer = "Sony Computer Entertainment",
            Model = "SCPH-77004",
            Colour = "Satin Silver",
            ReleaseDate = new ReleaseDateDto(2004, 10, 29),
            Status = CollectionStatus.Owned,
            Region = Region.NtscJ,
            Completeness = Completeness.CompleteInBox,
            Condition = ItemCondition.VeryGood,
            PurchaseDate = firstOfTheMonth,
            PurchasePrice = 79.5m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            Notes = "The tray sticks."
        });
    }

    [Fact]
    public async Task AddConsole_WithoutSystemAndManufacturer_MarksWhatIsMissing()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.Button("Save").ClickAsync();

        await Expect(dialog.Field("System")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(dialog.Field("Manufacturer")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(dialog.Root.GetByText("The Manufacturer field is required.")).ToBeVisibleAsync();
        await ExpectNothingStoredAsync();
    }

    [Theory]
    [InlineData("", "", "Enter the release year as well.")]
    [InlineData("2001", "30", "That day does not exist in the release month.")]
    public async Task AddConsole_WithAnImpossibleReleaseDate_SaysWhatIsWrong(string year, string day, string problem)
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("System", "GameCube");
        await dialog.FillAsync("Release year", year);
        await dialog.ChooseAsync("Month", "February");
        await dialog.FillAsync("Day", day);
        await dialog.Button("Save").ClickAsync();

        await Expect(dialog.Root.GetByText(problem)).ToBeVisibleAsync();
        await ExpectNothingStoredAsync();
    }

    [Fact]
    public async Task AddConsole_ThatIsWellKnown_FillsInItsManufacturer()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("System", "Dreamcast");

        await Expect(dialog.Field("Manufacturer")).ToHaveValueAsync("Sega");
    }

    [Fact]
    public async Task AddConsole_ForTheWishlist_ForgetsThePurchase()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("System", "Virtual Boy");
        await dialog.FillAsync("Price paid", "50");
        await dialog.ChooseAsync("Status", "Wishlist");
        await Expect(dialog.Field("Price paid")).ToBeHiddenAsync();
        await Expect(dialog.Field("Purchase date")).ToBeHiddenAsync();
        await dialog.SaveAsync();

        await Expect(App.Item("Virtual Boy").WishlistBadge).ToBeVisibleAsync();
        (await user.GetConsoleAsync("Virtual Boy")).Should()
            .BeEquivalentTo(new { Status = CollectionStatus.Wishlist, PurchasePrice = (decimal?)null });
    }

    private Task<DialogElement> OpenFormAsync() => App.OpenAddFormAsync("/consoles", "Add console");

    /// <summary>Loads the page again, which closes the form.</summary>
    private async Task ExpectNothingStoredAsync()
    {
        await App.OpenAsync("/consoles");
        await Expect(Page.GetByText("No consoles yet.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task AddConsole_WithoutASystem_AsksForIt()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.Button("Save").ClickAsync();

        await Expect(dialog.Root.GetByText("The System field is required.")).ToBeVisibleAsync();
    }
}
