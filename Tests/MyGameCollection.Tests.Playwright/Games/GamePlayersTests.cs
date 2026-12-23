using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GamePlayersTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Multiplayer_Ticked_AsksWithHowManyAndHow()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Overcooked"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Overcooked");
        await Expect(form.Option("Multiplayer")).ToBeVisibleAsync();
        await Expect(form.Field("Players on one console")).ToBeHiddenAsync();

        await form.Option("Multiplayer").ClickAsync();
        await form.FillAsync("Players on one console", "4");
        await form.Option("Couch co-op").ClickAsync();
        await form.Option("Split-screen").ClickAsync();
        await form.FillAsync("Players online", "8");
        await form.Option("Online co-op").ClickAsync();
        await form.SaveAsync();

        (await user.GetGameAsync("Overcooked")).Players.Should().Be(new PlayerModesDto
        {
            Multiplayer = true,
            MaxLocalPlayers = 4,
            CouchCoop = true,
            SplitScreen = true,
            MaxOnlinePlayers = 8,
            OnlineCoop = true
        });
    }

    [Fact]
    public async Task Multiplayer_Unticked_ForgetsItsDetails()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Overcooked") with
        {
            Players = new PlayerModesDto { SinglePlayer = true, Multiplayer = true, MaxLocalPlayers = 4, CouchCoop = true }
        });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Overcooked");
        await Expect(form.Field("Players on one console")).ToHaveValueAsync("4");

        await form.Option("Multiplayer").ClickAsync();
        await Expect(form.Field("Players on one console")).ToBeHiddenAsync();
        await form.SaveAsync();

        (await user.GetGameAsync("Overcooked")).Players.Should().Be(new PlayerModesDto { SinglePlayer = true });
    }

    [Fact]
    public async Task Details_OfAMultiplayerGame_SayWithHowManyAndHow()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Overcooked") with
        {
            Players = new PlayerModesDto
            {
                Multiplayer = true, MaxLocalPlayers = 4, CouchCoop = true, SplitScreen = true, MaxOnlinePlayers = 8, OnlineCoop = true
            }
        });

        await App.OpenAsync("/games");
        var details = await App.OpenDetailsAsync("Overcooked");

        await Expect(details.Detail("Single-player")).ToHaveTextAsync("No");
        await Expect(details.Detail("On one console")).ToHaveTextAsync("Up to 4 players on one console, co-op, split screen");
        await Expect(details.Detail("Online")).ToHaveTextAsync("Up to 8 players online, co-op");
    }
}
