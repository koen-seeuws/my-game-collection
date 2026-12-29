using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accessories;

public sealed class AccessoriesPageTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Accessories_WithoutAny_InviteToAddOne()
    {
        await SignInAsync();

        await App.OpenAsync("/accessories");

        await Expect(Page.GetByText("No accessories yet. Grab a controller!")).ToBeVisibleAsync();
        await Expect(App.Button("Add accessory")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Card_OfAnOwnedAccessory_ShowsWhatMattersMost()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("WaveBird") with
        {
            Platform = "GameCube",
            Manufacturer = "Nintendo",
            PurchasePrice = 45.5m,
            Notes = "The receiver is missing."
        }, TestPictures.Blue);

        await App.OpenAsync("/accessories");

        var card = App.Item("WaveBird");
        await Expect(card.Subtitle).ToHaveTextAsync("GameCube · Nintendo");
        await Expect(card.Price).ToContainTextAsync("45,50");
        await Expect(card.NotesIcon).ToBeVisibleAsync();
        await Expect(card.Picture).ToBeVisibleAsync();
        await Expect(card.WishlistBadge).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Card_ShowsHowManyThereAre_WhenMoreThanOne()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("DualShock 2") with { Quantity = 4 });
        await user.AddAsync(Items.Accessory("WaveBird"));

        await App.OpenAsync("/accessories");

        await Expect(App.Item("DualShock 2").Count).ToHaveTextAsync("×4");
        await Expect(App.Item("WaveBird").Root).ToBeVisibleAsync();
        await Expect(App.Item("WaveBird").Count).ToHaveTextAsync("");
    }

    [Fact]
    public async Task Card_ShowsWhatKindOfAccessoryItIs()
    {
        var names = new Dictionary<AccessoryType, string>
        {
            [AccessoryType.Controller] = "Controller",
            [AccessoryType.Peripheral] = "Peripheral",
            [AccessoryType.Storage] = "Memory & storage",
            [AccessoryType.AudioVideo] = "Audio & video",
            [AccessoryType.CableOrPower] = "Cable & power",
            [AccessoryType.Figure] = "Figure",
            [AccessoryType.Other] = "Other"
        };
        var user = await SignInAsync();
        foreach (var type in names.Keys)
            await user.AddAsync(Items.Accessory($"My {type}", type));

        await App.OpenAsync("/accessories");

        foreach (var (type, name) in names)
            await Expect(App.Item($"My {type}").Tags).ToHaveTextAsync([name]);
    }

    [Theory]
    [InlineData("System", "WaveBird", "Zapper", "DualShock 2", "Memory Card", "HDMI Cable")]
    [InlineData("Type", "WaveBird", "DualShock 2", "Zapper", "Memory Card", "HDMI Cable")]
    [InlineData("Name", "DualShock 2", "HDMI Cable", "Memory Card", "WaveBird", "Zapper")]
    [InlineData("Recently bought", "HDMI Cable", "DualShock 2", "WaveBird", "Zapper", "Memory Card")]
    // Unknown comes last.
    [InlineData("Recently added", "WaveBird", "DualShock 2", "HDMI Cable", "Zapper", "Memory Card")]
    public async Task SortBy_OrdersTheAccessories(string sort, params string[] expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("Memory Card", AccessoryType.Storage) with { Platform = "PlayStation 2" });
        await user.AddAsync(Items.Accessory("Zapper", AccessoryType.Peripheral) with { Platform = "NES", PurchaseDate = new DateOnly(2020, 6, 1) });
        await user.AddAsync(Items.Accessory("HDMI Cable", AccessoryType.CableOrPower) with { PurchaseDate = new DateOnly(2024, 6, 1) });
        await user.AddAsync(Items.Accessory("DualShock 2") with { Platform = "PlayStation 2", PurchaseDate = new DateOnly(2023, 6, 1) });
        await user.AddAsync(Items.Accessory("WaveBird") with { Platform = "GameCube", PurchaseDate = new DateOnly(2022, 6, 1) });
        await user.SetAddedAtAsync("Memory Card", null);
        await user.SetAddedAtAsync("Zapper", null);
        await App.OpenAsync("/accessories");

        await App.SortByAsync(sort);

        await Expect(App.ItemTitles).ToHaveTextAsync(expected);
    }
}
