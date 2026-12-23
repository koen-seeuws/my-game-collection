namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>A platform in the table on the dashboard.</summary>
public sealed class PlatformRowElement(ILocator root)
{
    public ILocator Games => root.GetByRole(AriaRole.Cell).Nth(1);
    public ILocator WishedGames => root.GetByRole(AriaRole.Cell).Nth(2);

    /// <summary>The console to play the games on is in the collection.</summary>
    public ILocator ConsoleIcon => root.Locator(".has-console");

    /// <summary>There is no console to play the games on.</summary>
    public ILocator NoConsoleIcon => root.Locator(".no-console");
}
