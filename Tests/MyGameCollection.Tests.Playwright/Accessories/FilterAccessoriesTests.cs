using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Accessories;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accessories;

public sealed class FilterAccessoriesTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Theory]
    [InlineData("dual")]
    [InlineData("playstation")]
    [InlineData("sony")]
    [InlineData("scph")]
    [InlineData("ocean")]
    [InlineData("flea market")]
    public async Task Search_FindsAccessoriesByAnyOfTheirDetails(string search)
    {
        await OpenWithAsync(
            Items.Accessory("DualShock 2") with
            {
                Platform = "PlayStation 2",
                Manufacturer = "Sony",
                Model = "SCPH-10010",
                Colour = "Ocean Blue",
                Notes = "From the flea market."
            },
            Items.Accessory("Zapper") with { Platform = "NES", Manufacturer = "Nintendo" });

        await App.SearchField.FillAsync(search);

        await Expect(App.ItemTitles).ToHaveTextAsync(["DualShock 2"]);
    }

    [Fact]
    public async Task Search_WithoutResults_SaysNothingMatches()
    {
        await OpenWithAsync(Items.Accessory("Zapper"));

        await App.SearchField.FillAsync("DualShock");

        await Expect(Page.GetByText("No accessories match your filters.")).ToBeVisibleAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Filters_ThatLeaveSomething_SayHowMuchAndCanBeCleared()
    {
        await OpenWithAsync(
            Items.Accessory("DualShock 2") with { Platform = "PlayStation 2" },
            Items.Accessory("DualShock 3") with { Platform = "PlayStation 2" },
            Items.Accessory("Zapper") with { Platform = "NES" });

        await App.SearchField.FillAsync("DualShock");
        await App.Toolbar.Option("Owned").ClickAsync();
        await App.Toolbar.ChooseAsync("Type", "Controller");
        await App.Toolbar.ChooseAsync("Works with", "PlayStation 2");
        await Expect(Page.GetByText("2 accessories", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await App.Button("Clear filters").ClickAsync();

        await Expect(App.ItemTitles).ToHaveCountAsync(3);
        await Expect(App.Button("Clear filters")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task StatusFilter_ShowsOwnedOrWantedAccessories()
    {
        await OpenWithAsync(
            Items.Accessory("DualShock 2"),
            Items.Accessory("Zapper") with { Status = CollectionStatus.Wishlist });

        await App.Toolbar.Option("Owned").ClickAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["DualShock 2"]);

        await App.Toolbar.Option("Wishlist").ClickAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["Zapper"]);

        await App.Toolbar.Option("All").ClickAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["DualShock 2", "Zapper"]);
    }

    [Fact]
    public async Task TypeFilter_ShowsOnlyThatKind()
    {
        await OpenWithAsync(
            Items.Accessory("DualShock 2"),
            Items.Accessory("Memory Card", AccessoryType.Storage));

        await App.Toolbar.ChooseAsync("Type", "Memory & storage");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Memory Card"]);

        await App.Toolbar.ChooseAsync("Type", "All types");
        await Expect(App.ItemTitles).ToHaveTextAsync(["DualShock 2", "Memory Card"]);
    }

    [Theory]
    [InlineData("PlayStation 2", "DualShock 2", "Memory Card")]
    [InlineData("NES", "Zapper")]
    [InlineData("Any system", "HDMI Cable")]
    public async Task WorksWithFilter_ShowsOnlyWhatIsForThatSystem(string system, params string[] expected)
    {
        await OpenWithAsync(
            Items.Accessory("DualShock 2") with { Platform = "PlayStation 2" },
            Items.Accessory("Memory Card", AccessoryType.Storage) with { Platform = "PlayStation 2" },
            Items.Accessory("Zapper") with { Platform = "NES" },
            Items.Accessory("HDMI Cable", AccessoryType.CableOrPower));

        await App.Toolbar.ChooseAsync("Works with", system);

        await Expect(App.ItemTitles).ToHaveTextAsync(expected);
    }

    [Fact]
    public async Task WorksWithFilter_OffersTheSystemsThereAreAccessoriesFor()
    {
        await OpenWithAsync(
            Items.Accessory("Zapper") with { Platform = "NES" },
            Items.Accessory("WaveBird") with { Platform = "GameCube" },
            Items.Accessory("Game Boy Player") with { Platform = "GameCube" });

        await App.Toolbar.Field("Works with").ClickAsync();

        await Expect(App.Toolbar.ListOptions).ToHaveTextAsync(["All systems", "GameCube", "NES"]);
    }

    /// <summary>Opens the page of somebody with these accessories, and waits until they are all shown.</summary>
    private async Task OpenWithAsync(params AddAccessoryRequest[] accessories)
    {
        var user = await SignInAsync();
        foreach (var accessory in accessories)
            await user.AddAsync(accessory);

        await App.OpenAsync("/accessories");
        await Expect(App.ItemTitles).ToHaveCountAsync(accessories.Length);
    }
}
