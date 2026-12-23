namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>The figures about a collection.</summary>
public sealed class DashboardPage(IPage page)
{
    public ILocator GamesPerPlatform => page.Locator("#games-per-platform");

    /// <summary>The names below the chart of games per platform, the biggest platform first.</summary>
    public ILocator ChartLegend => GamesPerPlatform.Locator(".mud-chart-legend-item");

    /// <summary>The names in the table of platforms, in order.</summary>
    public ILocator PlatformNames => PlatformRows.Locator("td:first-child");

    public ILocator PlayProgress => page.Locator("#play-progress");

    private ILocator PlatformRows => page.Locator("#platforms tbody tr");

    /// <summary>One of the cards at the top, e.g. "Total spent".</summary>
    public StatCardElement Stat(string label) => new(page.Locator(".stat-card").Filter(new LocatorFilterOptions
    {
        Has = page.Locator(".stat-label").GetByText(label, new LocatorGetByTextOptions { Exact = true })
    }));

    public PlatformRowElement Platform(string name) => new(PlatformRows.Filter(new LocatorFilterOptions
    {
        Has = page.GetByRole(AriaRole.Cell, new PageGetByRoleOptions { Name = name, Exact = true })
    }));

    /// <summary>The rows of a panel that divides the games, e.g. one row per format.</summary>
    /// <param name="panelId">"formats", "completeness" or "play-progress".</param>
    public ILocator Breakdown(string panelId) => page.Locator($"#{panelId} .breakdown-item");
}
