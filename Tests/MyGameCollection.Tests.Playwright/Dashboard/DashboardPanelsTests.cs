using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Dashboard;

/// <summary>The panels below the figures: the platforms, and how the games are divided.</summary>
public sealed class DashboardPanelsTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private DashboardPage Dashboard => new(Page);

    [Fact]
    public async Task Platforms_CountOwnedAndWishedGames()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Bloodborne", "PlayStation 4"));
        await user.AddAsync(Items.Game("Persona 5", "PlayStation 4"));
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hollow Knight") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/");

        // The platform with the most games comes first.
        await Expect(Dashboard.PlatformNames).ToHaveTextAsync(["PlayStation 4", "Nintendo Switch"]);
        await Expect(Dashboard.Platform("Nintendo Switch").Games).ToHaveTextAsync("1");
        await Expect(Dashboard.Platform("Nintendo Switch").WishedGames).ToHaveTextAsync("1");
        await Expect(Dashboard.Platform("PlayStation 4").Games).ToHaveTextAsync("2");
        await Expect(Dashboard.Platform("PlayStation 4").WishedGames).ToHaveTextAsync("0");
    }

    [Fact]
    public async Task Platforms_ShowWhetherThereIsAConsoleToPlayOn()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Console("Nintendo Switch"));
        await user.AddAsync(Items.Game("Bloodborne", "PlayStation 4"));
        await user.AddAsync(Items.Console("PlayStation 4", "Sony") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/");

        await Expect(Dashboard.Platform("Nintendo Switch").ConsoleIcon).ToBeVisibleAsync();
        await Expect(Dashboard.Platform("Nintendo Switch").NoConsoleIcon).ToHaveCountAsync(0);
        await Expect(Dashboard.Platform("PlayStation 4").NoConsoleIcon).ToBeVisibleAsync();
        await Expect(Dashboard.Platform("PlayStation 4").ConsoleIcon).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task GamesPerPlatform_AddsUpTheSmallestPlatformsAsOther()
    {
        var user = await SignInAsync();
        for (var number = 1; number <= 9; number++)
            await user.AddAsync(Items.Game($"Game {number}", $"Platform {number}"));
        await user.AddAsync(Items.Game("Game 10", "Platform 9"));

        await App.OpenAsync("/");

        await Expect(Dashboard.ChartLegend).ToHaveTextAsync(
            ["Platform 9", .. Enumerable.Range(1, 6).Select(number => $"Platform {number}"), "Other"]);
    }

    [Fact]
    public async Task GamesPerPlatform_WithOnlyWishedGames_SaysThereAreNone()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/");

        await Expect(Dashboard.GamesPerPlatform.GetByText("No games owned yet.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Formats_DivideTheOwnedGames()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Bloodborne"));
        await user.AddAsync(Items.Game("Hades") with { Format = GameFormat.Digital });
        await user.AddAsync(Items.Game("Control") with { Format = GameFormat.Subscription });
        await user.AddAsync(Items.Game("Hollow Knight") with { Format = GameFormat.Digital, Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/");

        await ExpectBreakdownAsync("formats", "Physical 2 (50%)", "Digital 1 (25%)", "Subscription 1 (25%)");
    }

    [Fact]
    public async Task Completeness_DividesTheOwnedPhysicalGames()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Bloodborne"));
        await user.AddAsync(Items.Game("Hades") with { Completeness = Completeness.Sealed });
        await user.AddAsync(Items.Game("Control") with { Completeness = Completeness.Loose });
        await user.AddAsync(Items.Game("Hollow Knight") with { Format = GameFormat.Digital });

        await App.OpenAsync("/");

        await ExpectBreakdownAsync("completeness",
            "Sealed 1 (25%)", "Complete in box 2 (50%)", "Boxed, no manual 0 (0%)", "Loose 1 (25%)");
    }

    [Fact]
    public async Task PlayProgress_DividesTheGamesWithAPlayStatus()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PlayStatus = PlayStatus.Completed });
        await user.AddAsync(Items.Game("Bloodborne") with { PlayStatus = PlayStatus.HundredPercent });
        await user.AddAsync(Items.Game("Hades") with { PlayStatus = PlayStatus.Playing });
        await user.AddAsync(Items.Game("Control") with { PlayStatus = PlayStatus.Playing });
        await user.AddAsync(Items.Game("Hollow Knight"));

        await App.OpenAsync("/");

        await Expect(Dashboard.PlayProgress.GetByText("2 of 4 tracked games finished · 1 not tracked")).ToBeVisibleAsync();
        await ExpectBreakdownAsync("play-progress",
            "Not started 0 (0%)", "Playing 2 (50%)", "On hold 0 (0%)", "Dropped 0 (0%)", "Completed 1 (25%)", "100% 1 (25%)");
    }

    [Fact]
    public async Task PlayProgress_WithoutAnyPlayStatus_ExplainsHowToSeeIt()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));

        await App.OpenAsync("/");

        await Expect(Dashboard.PlayProgress).ToContainTextAsync(
            "Set a play status on the games (Not started, Playing, Completed, 100%...) to see the progress here.");
        await Expect(Dashboard.Breakdown("play-progress")).ToHaveCountAsync(0);
    }

    /// <summary>Checks all rows of a panel, e.g. "Digital 1 (25%)".</summary>
    private Task ExpectBreakdownAsync(string panelId, params string[] rows) =>
        Expect(Dashboard.Breakdown(panelId)).ToHaveTextAsync(rows, new LocatorAssertionsToHaveTextOptions { UseInnerText = true });
}
