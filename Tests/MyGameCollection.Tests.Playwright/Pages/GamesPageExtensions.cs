namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>What only the games page has.</summary>
public static class GamesPageExtensions
{
    /// <summary>Checks which games are shown, in this order.</summary>
    public static Task ExpectGamesAsync(this AppPage app, params string[] titles) => Expect(app.ItemTitles).ToHaveTextAsync(titles);

    public static ILocator GroupByPlatformSwitch(this AppPage app) =>
        app.Toolbar.Root.GetByRole(AriaRole.Switch, new LocatorGetByRoleOptions { Name = "Group by platform", Exact = true });
}
