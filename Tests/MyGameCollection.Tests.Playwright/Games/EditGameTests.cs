using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class EditGameTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Edit_ClearingWhatIsOptional_ForgetsIt()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with
        {
            Edition = "Collector's Edition",
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 39.95m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            PlayStatus = PlayStatus.Playing,
            Series = "Celeste",
            Type = GameType.MainGame,
            Genres = ["Platform", "Indie"],
            AgeRating = "PEGI 7",
            ReleaseDate = new ReleaseDateDto(2018, 1, 25),
            Notes = "From the flea market."
        });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.FillAsync("Edition", "");
        await form.ClearAsync("Purchase date");
        await form.FillAsync("Price paid", "");
        await form.Option("Secondhand").ClickAsync();
        await form.ClearAsync("Play status");
        await form.FillAsync("Series", "");
        await form.ClearAsync("Type");
        await form.ClearAsync("Genres");
        await form.FillAsync("Age rating", "");
        await form.FillAsync("Day", "");
        await form.ClearAsync("Month");
        await form.FillAsync("Release year", "");
        await form.FillAsync("Notes", "");
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Edition = (string?)null,
            PurchaseDate = (DateOnly?)null,
            PurchasePrice = (decimal?)null,
            PurchaseOrigin = (PurchaseOrigin?)null,
            PlayStatus = (PlayStatus?)null,
            Series = (string?)null,
            Type = (GameType?)null,
            Genres = Array.Empty<string>(),
            AgeRating = (string?)null,
            ReleaseDate = (ReleaseDateDto?)null,
            Notes = (string?)null
        });
    }

    [Fact]
    public async Task Edit_Cancelled_ChangesNothing()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.FillAsync("Title", "Hades");
        await form.ConfirmAsync("Cancel");

        await App.ExpectGamesAsync("Celeste");
        (await user.GetGamesAsync()).Select(g => g.Title).Should().Equal("Celeste");
    }

    [Fact]
    public async Task Edit_RemovingADeveloper_KeepsTheOthers()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with
        {
            Developers = ["Maddy Makes Games", "Extremely OK Games"],
            Publishers = ["Maddy Makes Games"]
        });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.RemoveNameAsync("Developers", "Maddy Makes Games");
        await Expect(form.Names("Developers")).ToHaveTextAsync(["Extremely OK Games"]);
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Developers = new[] { "Extremely OK Games" },
            Publishers = new[] { "Maddy Makes Games" }
        });
    }

    [Fact]
    public async Task Edit_PlatformInOtherCasing_UsesTheUsualSpelling()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Pikmin", "GameCube"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Pikmin");

        await form.FillAsync("Platform", "wii u");
        await form.SaveAsync();

        await Expect(App.Item("Pikmin").Subtitle).ToHaveTextAsync("Wii U");
    }

    [Fact]
    public async Task Edit_WhenTheServerCantBeReached_KeepsTheFormToTryAgain()
    {
        const string saving = "**/api/games/*";
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");
        await form.FillAsync("Notes", "Still typing.");

        await Page.RouteAsync(saving, route => route.AbortAsync());
        await form.Button("Save").ClickAsync();
        await App.ExpectMessageAsync("'Celeste' is not saved: ");
        await Expect(form.Field("Notes")).ToHaveValueAsync("Still typing.");

        await Page.UnrouteAsync(saving);
        await form.SaveAsync();
        (await user.GetGameAsync("Celeste")).Notes.Should().Be("Still typing.");
    }

    [Fact]
    public async Task Edit_GameThatWasDeletedMeanwhile_SaysItNoLongerExists()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");
        await user.DeleteGameAsync("Celeste");

        await form.FillAsync("Notes", "Still typing.");
        await form.Button("Save").ClickAsync();

        await App.ExpectMessageAsync("'Celeste' can't be saved: it no longer exists.");
        await Expect(form.Field("Notes")).ToHaveValueAsync("Still typing.");
        await App.ExpectGamesAsync("Hades");
    }

    [Fact]
    public async Task Delete_GameThatWasDeletedMeanwhile_SaysItNoLongerExists()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades"));
        await App.OpenAsync("/games");
        var question = await App.AskToDeleteAsync("Celeste");
        await user.DeleteGameAsync("Celeste");

        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("That game no longer exists.");
        await Expect(App.Dialog("Celeste").Root).ToBeHiddenAsync();
        await App.ExpectGamesAsync("Hades");
    }
}
