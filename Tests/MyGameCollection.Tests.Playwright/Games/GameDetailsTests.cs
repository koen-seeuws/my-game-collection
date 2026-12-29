using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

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

        var question = await App.AskToDeleteAsync("Celeste");
        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Celeste' deleted.");
        await Expect(App.Dialog("Celeste").Root).ToBeHiddenAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
        (await user.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_Cancelled_GoesBackToTheDetails()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        var question = await App.AskToDeleteAsync("Celeste");
        await Expect(question.Root.GetByText("Are you sure you want to delete 'Celeste'?")).ToBeVisibleAsync();
        await question.ConfirmAsync("Cancel");

        var details = App.Dialog("Celeste");
        await Expect(details.Detail("Platform")).ToHaveTextAsync("Nintendo Switch");
        await Expect(details.Button("Delete")).ToBeFocusedAsync();
        await Expect(details.Button("Edit")).ToBeVisibleAsync();
        (await user.GetGamesAsync()).Should().ContainSingle();
    }

    [Theory]
    [InlineData(1400)]
    [InlineData(390)]
    [InlineData(320)]
    public async Task Delete_IsNextToEdit_OnEveryScreen(int width)
    {
        await Page.SetViewportSizeAsync(width, 844);
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        var details = await App.OpenDetailsAsync("Celeste");

        // Where they are in the dialog, whether it is still opening or not.
        const string position = "button => [button.offsetTop, button.offsetLeft, button.offsetLeft + button.offsetWidth]";
        var delete = await details.Button("Delete").EvaluateAsync<int[]>(position);
        var edit = await details.Button("Edit").EvaluateAsync<int[]>(position);
        edit[0].Should().Be(delete[0], "they are on the same row");
        edit[1].Should().BeInRange(delete[2], delete[2] + 16, "nothing is in between");
    }

    [Fact]
    public async Task Delete_WhenTheServerCantBeReached_KeepsTheDetailsToTryAgain()
    {
        const string deleting = "**/api/games/*";
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        await Page.RouteAsync(deleting, route => route.AbortAsync());
        var question = await App.AskToDeleteAsync("Celeste");
        await question.ConfirmAsync("Delete");
        await App.ExpectMessageAsync("Something went wrong: The server can't be reached.");
        await Expect(App.Dialog("Celeste").Button("Edit")).ToBeVisibleAsync();

        await Page.UnrouteAsync(deleting);
        await App.Dialog("Celeste").Button("Delete").ClickAsync();
        await question.ConfirmAsync("Delete");
        await App.ExpectMessageAsync("'Celeste' deleted.");
        (await user.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_DoubleClicked_KeepsTheQuestionOpen()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        var details = await App.OpenDetailsAsync("Celeste");
        await details.Button("Delete").DblClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Celeste' deleted.");
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Delete_WhileItIsBeingDeleted_CanNotBePressedAgainNorEdited()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var goOn = await Page.HoldDeletingAsync();

        var question = await App.AskToDeleteAsync("Celeste");
        var details = App.Dialog("Celeste");
        await question.ConfirmAsync("Delete");
        await Expect(details.Button("Delete")).ToBeDisabledAsync();
        await Expect(details.Button("Edit")).ToBeDisabledAsync();
        await Expect(details.Button("Delete")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Enter");
        goOn.SetResult();

        await App.ExpectMessageAsync("'Celeste' deleted.");
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Delete_ClosingTheDetailsMeanwhile_StillRemovesTheGame()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var goOn = await Page.HoldDeletingAsync();

        var question = await App.AskToDeleteAsync("Celeste");
        await question.ConfirmAsync("Delete");
        await App.Dialog("Celeste").ConfirmAsync("Close");
        goOn.SetResult();

        await App.ExpectMessageAsync("'Celeste' deleted.");
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Form_DoesNotOfferToDelete()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        var form = await App.OpenEditFormAsync("Celeste");

        await Expect(form.Button("Save")).ToBeVisibleAsync();
        await Expect(form.Button("Delete")).ToHaveCountAsync(0);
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
