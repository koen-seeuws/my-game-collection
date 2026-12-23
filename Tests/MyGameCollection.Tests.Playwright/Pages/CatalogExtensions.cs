using System.Globalization;

namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>The parts of the forms of games, consoles and add-ons that are about IGDB and ScanDex.</summary>
public static class CatalogExtensions
{
    /// <summary>One of the platforms the picked game was released on.</summary>
    public static ILocator ReleasedOn(this DialogElement dialog, string platform) => dialog.Button(platform);

    /// <summary>One of the editions of the picked game, or models of the picked console, that IGDB knows.</summary>
    /// <remarks>The year it came out is also part of the button's name.</remarks>
    public static ILocator Version(this DialogElement dialog, string name) =>
        dialog.Root.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = name });

    /// <summary>Updates the form of an item that was picked from IGDB before.</summary>
    public static async Task RefreshFromCatalogAsync(this DialogElement dialog)
    {
        await dialog.Button("Refresh from IGDB").ClickAsync();
        await Expect(dialog.Root.GetByText("Updated from IGDB. Save to keep the changes.")).ToBeVisibleAsync();
    }

    public static async Task ExpectReleaseDateAsync(this DialogElement dialog, DateOnly date)
    {
        await Expect(dialog.Field("Release year")).ToHaveValueAsync(date.Year.ToString(CultureInfo.InvariantCulture));
        await Expect(dialog.Field("Month")).ToHaveValueAsync(date.ToString("MMMM", CultureInfo.InvariantCulture));
        await Expect(dialog.Field("Day")).ToHaveValueAsync(date.Day.ToString(CultureInfo.InvariantCulture));
    }
}
