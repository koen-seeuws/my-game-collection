using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameSortingTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Theory]
    // Only known by its year comes before the dates in that year; unknown comes last.
    [InlineData("Release date", "Celeste", "Bayonetta", "animal Crossing", "Doom")]
    [InlineData("Recently purchased", "Doom", "animal Crossing", "Bayonetta", "Celeste")]
    // Free comes before unknown.
    [InlineData("Price paid", "animal Crossing", "Bayonetta", "Doom", "Celeste")]
    // Completed without a date comes after those with one, but before what was not completed.
    [InlineData("Recently completed", "Doom", "Bayonetta", "Celeste", "animal Crossing")]
    public async Task SortBy_PutsTheGamesInThatOrder(string sort, params string[] expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Bayonetta") with
        {
            ReleaseDate = new ReleaseDateDto(2009, 10, 29),
            PurchaseDate = new DateOnly(2020, 1, 15),
            PurchasePrice = 10,
            PlayStatus = PlayStatus.Completed,
            CompletedOn = new DateOnly(2021, 5, 1)
        });
        await user.AddAsync(Items.Game("Celeste") with
        {
            ReleaseDate = new ReleaseDateDto(2009),
            PlayStatus = PlayStatus.HundredPercent
        });
        await user.AddAsync(Items.Game("Doom") with
        {
            PurchaseDate = new DateOnly(2024, 2, 3),
            PurchasePrice = 0,
            PlayStatus = PlayStatus.Completed,
            CompletedOn = new DateOnly(2024, 3, 1)
        });
        await user.AddAsync(Items.Game("animal Crossing") with
        {
            ReleaseDate = new ReleaseDateDto(2020, 3, 20),
            PurchaseDate = new DateOnly(2022, 6, 7),
            PurchasePrice = 50,
            PlayStatus = PlayStatus.Playing
        });
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("animal Crossing", "Bayonetta", "Celeste", "Doom");

        await App.SortByAsync(sort);

        await App.ExpectGamesAsync(expected);
    }

    [Fact]
    public async Task SortBy_Title_IsHowThePageStarts_WhateverTheCasing()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("animal Crossing"));
        await user.AddAsync(Items.Game("Bayonetta"));
        await App.OpenAsync("/games");

        await App.ExpectGamesAsync("animal Crossing", "Bayonetta", "Celeste");
        await Expect(App.Toolbar.Field("Sort by")).ToHaveTextAsync("Title");
    }

    [Fact]
    public async Task GroupByPlatform_PutsGamesBelowTheirPlatform_WithHowManyThereAre()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste", "Nintendo Switch"));
        await user.AddAsync(Items.Game("Hades", "Nintendo Switch"));
        await user.AddAsync(Items.Game("Pikmin", "GameCube"));
        await App.OpenAsync("/games");
        await App.ExpectGamesAsync("Celeste", "Hades", "Pikmin");
        await Expect(App.GroupTitles).ToHaveCountAsync(0);

        await App.GroupByPlatformSwitch().ClickAsync();

        await Expect(App.GroupTitles).ToHaveTextAsync(["GameCube 1", "Nintendo Switch 2"]);
        await App.ExpectGamesAsync("Pikmin", "Celeste", "Hades");
    }
}
