using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Dashboard;

public sealed class EmptyDashboardTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private DashboardPage Dashboard => new(Page);

    private ILocator EmptyShelf => Page.GetByText("Your shelf is still empty");

    [Fact]
    public async Task EmptyShelf_AddingAGame_ShowsTheFigures()
    {
        await SignInAsync();
        await App.OpenAsync("/");
        await Expect(EmptyShelf).ToBeVisibleAsync();

        await App.Button("Add a game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await dialog.FillAsync("Title", "Celeste");
        await dialog.FillAsync("Platform", "Nintendo Switch");
        await dialog.SaveAsync();

        await Expect(Dashboard.Stat("Games").Value).ToHaveTextAsync("1");
        await Expect(EmptyShelf).ToBeHiddenAsync();
    }

    [Fact]
    public async Task EmptyShelf_AddingAConsole_ShowsTheFigures()
    {
        await SignInAsync();
        await App.OpenAsync("/");
        await Expect(EmptyShelf).ToBeVisibleAsync();

        await App.Button("Add a console").ClickAsync();
        var dialog = App.Dialog("Add console");
        await dialog.FillAsync("System", "Nintendo Switch");
        await dialog.FillAsync("Manufacturer", "Nintendo");
        await dialog.SaveAsync();

        await Expect(Dashboard.Stat("Consoles").Value).ToHaveTextAsync("1");
        await Expect(EmptyShelf).ToBeHiddenAsync();
    }

    [Fact]
    public async Task EmptyShelf_OfSomebodyWhoCanOpenAnotherCollection_StaysEmpty()
    {
        var other = await CreateUserAsync("Peach");
        await other.AddAsync(Items.Game("Celeste"));
        var user = await SignInAsync();
        await other.ShareWithAsync(user, CollectionRole.Editor);

        await App.OpenAsync("/");

        await Expect(EmptyShelf).ToBeVisibleAsync();
    }
}
