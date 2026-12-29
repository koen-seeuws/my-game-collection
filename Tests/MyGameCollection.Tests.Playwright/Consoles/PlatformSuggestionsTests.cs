using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Consoles;

public sealed class PlatformSuggestionsTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    /// <summary>The consoles by manufacturer, and then the other platforms by name; not in the order they were added.</summary>
    [Theory]
    [InlineData("/games", "Add game", "Add game", "Platform", "GameCube", "Wii", "Dreamcast", "Game Boy", "PC")]
    [InlineData("/consoles", "Add console", "Add console", "System", "GameCube", "Wii", "Dreamcast", "Game Boy", "PC")]
    // This page doesn't know the games.
    [InlineData("/accessories", "Add accessory", "Add accessory", "Works with", "GameCube", "Wii", "Dreamcast")]
    [InlineData("/wishlist", "Wish for a game", "Add game to wishlist", "Platform", "GameCube", "Wii", "Dreamcast", "Game Boy", "PC")]
    public async Task Form_SuggestsThePlatformsInTheCollectionFirst(string path, string button, string title, string field, params string[] expected)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Dreamcast", "Sega"));
        await user.AddAsync(Items.Console("Wii"));
        await user.AddAsync(Items.Console("GameCube"));
        await user.AddAsync(Items.Game("Celeste", "PC"));
        await user.AddAsync(Items.Game("Tetris", "Game Boy"));
        await user.AddAsync(Items.Accessory("Arcade stick") with { Status = CollectionStatus.Wishlist });
        await App.OpenAsync(path);
        // The form only knows the platforms once the page has loaded.
        await Expect(App.ItemTitles.First).ToBeVisibleAsync();

        await App.Button(button).ClickAsync();
        var form = App.Dialog(title);
        await form.Field(field).ClickAsync();

        for (var i = 0; i < expected.Length; i++)
            await Expect(form.ListOptions.Nth(i)).ToHaveTextAsync(expected[i]);
    }
}
