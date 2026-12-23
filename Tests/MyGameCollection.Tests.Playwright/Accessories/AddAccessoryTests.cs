using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accessories;

public sealed class AddAccessoryTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task AddAccessory_WithOnlyAName_IsAControllerForAnySystem()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("Name", "Arcade Stick");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Arcade Stick' added.");
        await Expect(App.Item("Arcade Stick").Subtitle).ToHaveTextAsync("Any system");
        await Expect(App.Item("Arcade Stick").Tags).ToHaveTextAsync(["Controller"]);
    }

    [Fact]
    public async Task AddAccessory_WithEverythingFilledIn_KeepsEverything()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync();
        var firstOfTheMonth = DateOnly.FromDateTime(DateTime.Today.AddDays(1 - DateTime.Today.Day));

        await dialog.FillAsync("Name", "Memory Card (8 MB)");
        await dialog.ChooseAsync("Type", "Memory & storage");
        await dialog.FillAsync("Works with", "PlayStation 2");
        await dialog.FillAsync("Manufacturer", "Mad Catz");
        await dialog.FillAsync("Model", "SCPH-10020");
        await dialog.FillAsync("Colour / edition", "Ocean Blue");
        await dialog.FillAsync("Quantity", "3");
        await dialog.ChooseAsync("Region", "Region free");
        await dialog.ChooseAsync("Completeness", "Sealed");
        await dialog.ChooseAsync("Condition", "Mint");
        await dialog.PickDayAsync("Purchase date", 1);
        await dialog.FillAsync("Price paid", "19.75");
        await dialog.Option("New").ClickAsync();
        await dialog.FillAsync("Notes", "One for each game.");
        await dialog.SaveAsync();

        (await user.GetAccessoryAsync("Memory Card (8 MB)")).Should().BeEquivalentTo(new
        {
            Type = AccessoryType.Storage,
            Platform = "PlayStation 2",
            Manufacturer = "Mad Catz",
            Model = "SCPH-10020",
            Colour = "Ocean Blue",
            Quantity = 3,
            Status = CollectionStatus.Owned,
            Region = Region.RegionFree,
            Completeness = Completeness.Sealed,
            Condition = ItemCondition.Mint,
            PurchaseDate = firstOfTheMonth,
            PurchasePrice = 19.75m,
            PurchaseOrigin = PurchaseOrigin.New,
            Notes = "One for each game."
        });
    }

    [Fact]
    public async Task AddAccessory_WithoutName_SaysWhatIsMissing()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.Button("Save").ClickAsync();

        await Expect(dialog.Root.GetByText("The Name field is required.")).ToBeVisibleAsync();
        await App.OpenAsync("/accessories");
        await Expect(Page.GetByText("No accessories yet.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task AddAccessory_ForTheWishlist_ForgetsThePurchase()
    {
        var user = await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("Name", "Power Glove");
        await dialog.FillAsync("Price paid", "50");
        await dialog.ChooseAsync("Status", "Wishlist");
        await Expect(dialog.Field("Price paid")).ToBeHiddenAsync();
        await dialog.SaveAsync();

        await Expect(App.Item("Power Glove").WishlistBadge).ToBeVisibleAsync();
        (await user.GetAccessoryAsync("Power Glove")).Should()
            .BeEquivalentTo(new { Status = CollectionStatus.Wishlist, PurchasePrice = (decimal?)null });
    }

    [Fact]
    public async Task AddAccessory_ForAWellKnownSystem_FillsInItsManufacturer()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("Works with", "Dreamcast");

        await Expect(dialog.Field("Manufacturer")).ToHaveValueAsync("Sega");
    }

    [Theory]
    [InlineData("0", "1")]
    [InlineData("100", "99")]
    public async Task Quantity_OutsideTheLimits_BecomesTheNearestOneAllowed(string typed, string expected)
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();

        await dialog.FillAsync("Quantity", typed);

        await Expect(dialog.Field("Quantity")).ToHaveValueAsync(expected);
    }

    [Fact]
    public async Task Quantity_OfMoreThanOne_AsksThePriceOfAllTogether()
    {
        await SignInAsync();
        var dialog = await OpenFormAsync();
        var hint = dialog.Root.GetByText("For all of them together");
        await Expect(dialog.Field("Price paid")).ToBeVisibleAsync();
        await Expect(hint).ToBeHiddenAsync();

        await dialog.FillAsync("Quantity", "2");

        await Expect(hint).ToBeVisibleAsync();
    }

    private Task<DialogElement> OpenFormAsync() => App.OpenAddFormAsync("/accessories", "Add accessory");
}
