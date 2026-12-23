using System.Text.RegularExpressions;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Sharing;

public sealed class EditorTests(TestEnvironment environment) : SharingTest(environment)
{
    [Fact]
    public async Task Editor_IsToldWhoseCollectionItIs()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);

        await OpenCollectionOfAsync(owner, "/games");

        await Expect(SharedCollection.Banner).ToHaveTextAsync(
            $"This is the collection of {owner.Name}. You can change it: they see what you do.");
    }

    [Fact]
    public async Task Editor_SeesPricesAndNotes()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste") with { PurchasePrice = 39.95m, Notes = "From the flea market." });
        await owner.AddAsync("Celeste", Items.AddOn("Farewell") with { PurchasePrice = 5.50m });

        await OpenCollectionOfAsync(owner, "/games");
        await Expect(App.Item("Celeste").Price).ToContainTextAsync("39,95");
        await Expect(App.Item("Celeste").NotesIcon).ToBeVisibleAsync();
        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Price paid")).ToContainTextAsync("39,95");
        await Expect(details.Root.GetByText("From the flea market.")).ToBeVisibleAsync();
        await Expect(new GameAddOnsElement(details).Tags("Farewell")).ToHaveTextAsync([new Regex(".*"), new Regex(".*"), new Regex("€.*5,50|5,50.*€")]);
    }

    [Fact]
    public async Task Editor_SeesTotalSpentOnTheDashboard()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste") with { PurchasePrice = 39.95m });

        await OpenCollectionOfAsync(owner, "/");

        await Expect(new DashboardPage(Page).Stat("Total spent").Value).ToContainTextAsync("39,95");
    }

    [Fact]
    public async Task Editor_AddingAGame_AddsItToTheCollectionOfTheOwner()
    {
        var (owner, editor) = await SignInAsMemberAsync(CollectionRole.Editor);
        await OpenCollectionOfAsync(owner, "/games");

        await App.Button("Add game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await dialog.FillAsync("Title", "Celeste");
        await dialog.FillAsync("Platform", "Nintendo Switch");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' added.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Celeste"]);
        (await owner.GetGamesAsync()).Should().ContainSingle(game => game.Title == "Celeste");
        (await editor.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Editor_CanChangeAGame()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste"));
        await OpenCollectionOfAsync(owner, "/games");

        var dialog = await App.OpenEditFormAsync("Celeste");
        await dialog.FillAsync("Notes", "Lent to Luigi.");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' updated.");
        (await owner.GetGameAsync("Celeste")).Notes.Should().Be("Lent to Luigi.");
    }

    [Fact]
    public async Task Editor_CanDeleteAGame()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste"));
        await OpenCollectionOfAsync(owner, "/games");

        await App.Item("Celeste").DeleteButton.ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Celeste' deleted.");
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
        (await owner.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Editor_CanMoveAGameFromTheWishlistToTheCollection()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Hades") with { Status = CollectionStatus.Wishlist });
        await OpenCollectionOfAsync(owner, "/wishlist");

        await App.Item("Hades").GotItButton.ClickAsync();
        await App.Dialog("Got it!").ConfirmAsync("Add to collection");

        await App.ExpectMessageAsync("'Hades' is now part of the collection!");
        (await owner.GetGameAsync("Hades")).Status.Should().Be(CollectionStatus.Owned);
    }
}
