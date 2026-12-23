using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

/// <summary>What the tests about pictures share: nearly all of them are about the pictures of one game.</summary>
public abstract class PicturesTest(TestEnvironment environment) : PlaywrightTest(environment)
{
    protected const string Title = "Celeste";

    /// <summary>A picture from IGDB, as the app stores it: only its URL.</summary>
    protected const string IgdbUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/celeste.jpg";

    protected static FilePayload GreenFile { get; } = TestPictures.File("green.png", TestPictures.Green);
    protected static FilePayload BlueFile { get; } = TestPictures.File("blue.png", TestPictures.Blue);

    /// <summary>The picture on the game's card: its thumbnail.</summary>
    protected ILocator Thumbnail => App.Item(Title).Picture;

    protected EnlargedPictureElement Enlarged => new(Page);

    /// <summary>Signs in with an account that has one game, with these pictures.</summary>
    protected async Task<TestUser> SignInWithGameAsync(string? igdbUrl = null, params IEnumerable<byte[]> pictures)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game(Title) with { ThumbnailUrl = igdbUrl }, pictures);
        return user;
    }

    protected async Task<DialogElement> OpenDetailsAsync()
    {
        await App.OpenAsync("/games");
        return await App.OpenDetailsAsync(Title);
    }

    protected async Task<DialogElement> OpenFormAsync()
    {
        var details = await OpenDetailsAsync();
        await details.EditAsync();
        return details;
    }
}
