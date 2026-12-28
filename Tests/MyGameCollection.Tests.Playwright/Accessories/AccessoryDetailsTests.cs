using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Accessories;

public sealed class AccessoryDetailsTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Details_OfAnOwnedAccessory_ShowWhatWasFilledIn()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("Zapper", AccessoryType.Peripheral) with
        {
            Platform = "NES",
            Manufacturer = "Nintendo",
            Model = "NES-005",
            Colour = "Orange",
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 24.95m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            Notes = "Needs an old television."
        });
        await App.OpenAsync("/accessories");

        var details = await App.OpenDetailsAsync("Zapper");

        await Expect(details.Status).ToHaveTextAsync("Owned");
        await Expect(details.Detail("Kind")).ToHaveTextAsync("Peripheral");
        await Expect(details.Detail("Works with")).ToHaveTextAsync("NES");
        await Expect(details.Detail("Manufacturer")).ToHaveTextAsync("Nintendo");
        await Expect(details.Detail("Model")).ToHaveTextAsync("NES-005");
        await Expect(details.Detail("Colour")).ToHaveTextAsync("Orange");
        await Expect(details.Detail("Quantity")).ToHaveTextAsync("1");
        await Expect(details.Detail("Region")).ToHaveTextAsync("PAL");
        await Expect(details.Detail("Completeness")).ToHaveTextAsync("Complete in box");
        await Expect(details.Detail("Condition")).ToHaveTextAsync("Good");
        await Expect(details.Detail("Purchased")).ToHaveTextAsync("09/03/2024");
        await Expect(details.Detail("Price paid")).ToContainTextAsync("24,95");
        await Expect(details.Detail("Bought")).ToHaveTextAsync("Secondhand");
        await Expect(details.Root.GetByText("Needs an old television.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Details_OfSeveralAccessories_ShowThePriceOfAllTogether()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("DualShock 2") with { Quantity = 4, PurchasePrice = 60m });
        await App.OpenAsync("/accessories");

        var details = await App.OpenDetailsAsync("DualShock 2");

        await Expect(details.Detail("Quantity")).ToHaveTextAsync("4");
        await Expect(details.Detail("Price paid (all together)")).ToContainTextAsync("60,00");
    }

    [Fact]
    public async Task Details_OfAnAccessoryOnTheWishlist_SayNothingAboutThePurchase()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("Arcade Stick") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/accessories");

        var details = await App.OpenDetailsAsync("Arcade Stick");

        await Expect(details.Status).ToHaveTextAsync("Wishlist");
        await Expect(details.Detail("Works with")).ToHaveTextAsync("Any system");
        await Expect(details.Detail("Condition")).ToBeHiddenAsync();
        await Expect(details.Detail("Purchased")).ToBeHiddenAsync();
        await Expect(details.Detail("Price paid")).ToBeHiddenAsync();
        await Expect(details.Detail("Bought")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Edit_ChangesTheAccessory()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("DualShock") with { Platform = "PlayStation", PurchasePrice = 15m });
        await App.OpenAsync("/accessories");

        var form = await App.OpenEditFormAsync("DualShock");
        await form.FillAsync("Name", "DualShock 2");
        await form.FillAsync("Works with", "PlayStation 2");
        await form.FillAsync("Quantity", "2");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'DualShock 2' updated.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["DualShock 2"]);
        (await user.GetAccessoryAsync("DualShock 2")).Should().BeEquivalentTo(new { Platform = "PlayStation 2", Quantity = 2, PurchasePrice = 15m });
    }

    [Fact]
    public async Task Delete_Confirmed_RemovesTheAccessory()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("DualShock"));
        await user.AddAsync(Items.Accessory("Zapper"));
        await App.OpenAsync("/accessories");

        var question = await App.AskToDeleteAsync("DualShock");
        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'DualShock' deleted.");
        await Expect(App.Dialog("DualShock").Root).ToBeHiddenAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["Zapper"]);
        await App.OpenAsync("/accessories");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Zapper"]);
    }

    [Fact]
    public async Task Delete_Cancelled_KeepsTheAccessory()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("DualShock"));
        await App.OpenAsync("/accessories");

        var question = await App.AskToDeleteAsync("DualShock");
        await Expect(question.Root.GetByText("Are you sure you want to delete 'DualShock'?")).ToBeVisibleAsync();
        await question.ConfirmAsync("Cancel");

        await Expect(App.Dialog("DualShock").Button("Edit")).ToBeVisibleAsync();
        await App.OpenAsync("/accessories");
        await Expect(App.ItemTitles).ToHaveTextAsync(["DualShock"]);
    }
}
