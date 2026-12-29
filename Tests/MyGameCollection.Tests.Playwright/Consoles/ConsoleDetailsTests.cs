using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Consoles;

public sealed class ConsoleDetailsTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Details_OfAnOwnedConsole_ShowWhatWasFilledIn()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube") with
        {
            Model = "DOL-101",
            Colour = "Spice Orange",
            ReleaseDate = new ReleaseDateDto(2002, 5, 3),
            Region = Region.NtscJ,
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 89.95m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            Notes = "Without the handle."
        });
        await App.OpenAsync("/consoles");

        var details = await App.OpenDetailsAsync("GameCube");

        await Expect(details.Status).ToHaveTextAsync("Owned");
        await Expect(details.Detail("Manufacturer")).ToHaveTextAsync("Nintendo");
        await Expect(details.Detail("Model")).ToHaveTextAsync("DOL-101");
        await Expect(details.Detail("Colour")).ToHaveTextAsync("Spice Orange");
        await Expect(details.Detail("Released")).ToHaveTextAsync("3 May 2002");
        await Expect(details.Detail("Region")).ToHaveTextAsync("NTSC-J");
        await Expect(details.Detail("Completeness")).ToHaveTextAsync("Complete in box");
        await Expect(details.Detail("Condition")).ToHaveTextAsync("Good");
        await Expect(details.Detail("Purchased")).ToHaveTextAsync("09/03/2024");
        await Expect(details.Detail("Price paid")).ToContainTextAsync("89,95");
        await Expect(details.Detail("Bought")).ToHaveTextAsync("Secondhand");
        await Expect(details.Root.GetByText("Without the handle.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Details_OfAConsoleOnTheWishlist_SayNothingAboutThePurchase()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync("/consoles");

        var details = await App.OpenDetailsAsync("GameCube");

        await Expect(details.Status).ToHaveTextAsync("Wishlist");
        await Expect(details.Detail("Released")).ToHaveTextAsync("Unknown");
        await Expect(details.Detail("Condition")).ToBeHiddenAsync();
        await Expect(details.Detail("Purchased")).ToBeHiddenAsync();
        await Expect(details.Detail("Price paid")).ToBeHiddenAsync();
        await Expect(details.Detail("Bought")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Edit_ChangesTheConsole()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Wii") with { Colour = "White", PurchasePrice = 50m });
        await App.OpenAsync("/consoles");

        var form = await App.OpenEditFormAsync("Wii");
        await form.FillAsync("System", "Wii U");
        await form.FillAsync("Colour / edition", "Black");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Wii U' updated.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Wii U"]);
        (await user.GetConsoleAsync("Wii U")).Should().BeEquivalentTo(new { Manufacturer = "Nintendo", Colour = "Black", PurchasePrice = 50m });
    }

    [Fact]
    public async Task Delete_Confirmed_RemovesTheConsole()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Wii"));
        await user.AddAsync(Items.Console("Wii U"));
        await App.OpenAsync("/consoles");

        var question = await App.AskToDeleteAsync("Wii");
        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Wii' deleted.");
        await Expect(App.Dialog("Wii").Root).ToBeHiddenAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["Wii U"]);
        await App.OpenAsync("/consoles");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Wii U"]);
    }

    [Fact]
    public async Task Delete_Cancelled_KeepsTheConsole()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Wii"));
        await App.OpenAsync("/consoles");

        var question = await App.AskToDeleteAsync("Wii");
        await Expect(question.Root.GetByText("Are you sure you want to delete 'Wii'?")).ToBeVisibleAsync();
        await question.ConfirmAsync("Cancel");

        await Expect(App.Dialog("Wii").Button("Edit")).ToBeVisibleAsync();
        await App.OpenAsync("/consoles");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Wii"]);
    }
}
