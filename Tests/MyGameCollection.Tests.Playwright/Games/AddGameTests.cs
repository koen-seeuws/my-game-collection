using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class AddGameTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task AddGame_WithTitleAndPlatform_AppearsInTheCollection()
    {
        await SignInAsync();
        await App.OpenAsync("/games");

        await App.Button("Add game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await dialog.FillAsync("Title", "Celeste");
        await dialog.FillAsync("Platform", "Nintendo Switch");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' added.");
        await Expect(App.Item("Celeste").Subtitle).ToHaveTextAsync("Nintendo Switch");
    }

    [Fact]
    public async Task AddGame_WithoutTitleAndPlatform_SaysWhatIsMissing()
    {
        var user = await SignInAsync();
        await App.OpenAsync("/games");

        await App.Button("Add game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await dialog.Button("Save").ClickAsync();

        await Expect(dialog.Root.GetByText("The Title field is required.")).ToBeVisibleAsync();
        await Expect(dialog.Root.GetByText("The Platform field is required.")).ToBeVisibleAsync();
        (await user.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task AddGame_WithEverythingFilledIn_KeepsEverything()
    {
        var user = await SignInAsync();
        await App.OpenAsync("/games");
        var today = DateOnly.FromDateTime(DateTime.Today);

        await App.Button("Add game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await dialog.FillAsync("Title", "Hades");
        await dialog.FillAsync("Platform", "PlayStation 5");
        await dialog.FillAsync("Edition", "Limited Edition");
        await dialog.ChooseAsync("Completeness", "Boxed, no manual");
        await dialog.ChooseAsync("Condition", "Near mint");
        await dialog.PickDayAsync("Purchase date", today.Day);
        await dialog.FillAsync("Price paid", "24.99");
        await dialog.Option("Secondhand").ClickAsync();
        await dialog.ChooseAsync("Play status", "Playing");
        await dialog.FillAsync("Series", "Hades");
        await dialog.ChooseAsync("Type", "Main game");
        await dialog.AddNameAsync("Developers", "Supergiant Games");
        await dialog.AddNameAsync("Publishers", "Private Division");
        await dialog.ChooseAsync("Region", "NTSC-U");
        await dialog.FillAsync("Age rating", "PEGI 12");
        await dialog.FillAsync("Release year", "2021");
        await dialog.ChooseAsync("Month", "August");
        await dialog.FillAsync("Day", "13");
        await dialog.Option("Single-player").ClickAsync();
        await dialog.FillAsync("Notes", "A gift.");
        await dialog.SaveAsync();

        (await user.GetGameAsync("Hades")).Should().BeEquivalentTo(new
        {
            Platform = "PlayStation 5",
            Edition = "Limited Edition",
            Completeness = Completeness.Boxed,
            Condition = ItemCondition.NearMint,
            PurchaseDate = today,
            PurchasePrice = 24.99m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            PlayStatus = PlayStatus.Playing,
            Series = "Hades",
            Type = GameType.MainGame,
            Developers = new[] { "Supergiant Games" },
            Publishers = new[] { "Private Division" },
            Region = Region.NtscU,
            AgeRating = "PEGI 12",
            ReleaseDate = new ReleaseDateDto(2021, 8, 13),
            Players = new { SinglePlayer = true, Multiplayer = false },
            Notes = "A gift."
        });
    }

    [Fact]
    public async Task AddGame_Cancelled_AddsNothing()
    {
        var user = await SignInAsync();
        await App.OpenAsync("/games");

        await App.Button("Add game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await dialog.FillAsync("Title", "Celeste");
        await dialog.ConfirmAsync("Cancel");

        (await user.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task AddGame_ThatIsDigital_AsksNothingAboutTheBox()
    {
        await SignInAsync();
        await App.OpenAsync("/games");

        await App.Button("Add game").ClickAsync();
        var dialog = App.Dialog("Add game");
        await Expect(dialog.Field("Completeness")).ToBeVisibleAsync();
        await dialog.Option("Digital").ClickAsync();

        await Expect(dialog.Field("Completeness")).ToBeHiddenAsync();
        await Expect(dialog.Field("Condition")).ToBeHiddenAsync();
        await Expect(dialog.Field("Price paid")).ToBeVisibleAsync();
    }
}
