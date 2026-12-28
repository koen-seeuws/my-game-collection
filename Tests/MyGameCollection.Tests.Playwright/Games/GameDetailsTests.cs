using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameDetailsTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Details_OfAnOwnedGame_ShowWhatWasFilledIn()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with
        {
            Edition = "Collector's Edition",
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 39.95m,
            Notes = "From the flea market."
        });
        await App.OpenAsync("/games");

        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Platform")).ToHaveTextAsync("Nintendo Switch");
        await Expect(details.Detail("Edition")).ToHaveTextAsync("Collector's Edition");
        await Expect(details.Detail("Purchased")).ToContainTextAsync("2024");
        await Expect(details.Detail("Price paid")).ToContainTextAsync("39,95");
        await Expect(details.Root.GetByText("From the flea market.")).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData("Europe/Brussels", "24/12/2026")]
    [InlineData("America/New_York", "23/12/2026")]
    public async Task Details_ShowOnWhichDayItWasAdded_WhereTheUserIs(string timeZone, string day)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.SetAddedAtAsync("Celeste", new DateTime(2026, 12, 23, 23, 30, 0, DateTimeKind.Utc));
        var browser = await Context.NewCDPSessionAsync(Page);
        await browser.SendAsync("Emulation.setTimezoneOverride", new Dictionary<string, object> { ["timezoneId"] = timeZone });
        await App.OpenAsync("/games");

        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Added on")).ToHaveTextAsync(day);
    }

    [Fact]
    public async Task Details_OfAGameFromBeforeTheDateWasKept_SayNothingAboutIt()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.SetAddedAtAsync("Celeste", null);
        await App.OpenAsync("/games");

        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Purchased")).ToBeVisibleAsync();
        await Expect(details.Detail("Added on")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Edit_ChangesTheGame()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celest"), TestPictures.Green);
        await App.OpenAsync("/games");
        await Expect(App.Item("Celest").Picture).ToBeVisibleAsync();

        var details = await App.OpenDetailsAsync("Celest");
        await details.EditAsync();
        var form = App.Dialog("Celest");
        await form.FillAsync("Title", "Celeste");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' updated.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Celeste"]);
    }

    [Fact]
    public async Task Delete_Confirmed_RemovesTheGame()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        await App.Item("Celeste").DeleteButton.ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Celeste' deleted.");
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
        (await user.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task PickFromIgdb_FillsInTheForm()
    {
        await SignInAsync();
        var dialog = await App.OpenAddFormAsync("/games", "Add game");
        await dialog.PickFromCatalogAsync("Super Mario Odyssey");

        await Expect(dialog.Field("Title")).ToHaveValueAsync("Super Mario Odyssey");
        await Expect(dialog.Field("Platform")).ToHaveValueAsync("Nintendo Switch");
    }
}
