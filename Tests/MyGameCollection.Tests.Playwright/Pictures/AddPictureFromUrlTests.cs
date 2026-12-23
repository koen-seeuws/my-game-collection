using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

public sealed class AddPictureFromUrlTests(TestEnvironment environment) : PicturesTest(environment)
{
    [Fact]
    public async Task AddFromUrl_OfAPicture_KeepsACopy()
    {
        var user = await SignInWithGameAsync();
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.AddFromUrlAsync(FakePictureDownloadService.PictureUrl);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Blue);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Blue);
        var game = await user.GetGameAsync(Title);
        game.PictureKeys.Should().ContainSingle();
        game.ThumbnailUrl.Should().BeNull();
    }

    [Theory]
    [InlineData(FakePictureDownloadService.PageUrl,
        "That URL is not a JPEG, PNG or WebP picture. Copy the URL of the picture itself, not of the page it is on.")]
    [InlineData(FakePictureDownloadService.MissingUrl, "That picture could not be downloaded.")]
    [InlineData("pictures.example.com/box.png", "Enter the full URL of a picture, starting with https://.")]
    public async Task AddFromUrl_WithoutAPicture_SaysWhyAndLetsTheUserTryAgain(string url, string problem)
    {
        await SignInWithGameAsync();
        var pictures = new ItemPicturesElement(await OpenFormAsync());

        await pictures.AddFromUrlAsync(url);
        await Expect(pictures.UrlDialog.Root.GetByText(problem)).ToBeVisibleAsync();
        await Expect(pictures.All).ToHaveCountAsync(0);

        await pictures.SubmitUrlAsync(FakePictureDownloadService.PictureUrl);
        await Expect(pictures.UrlDialog.Root).ToBeHiddenAsync();
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Blue);
    }

    [Fact]
    public async Task AddFromUrl_Cancelled_AddsNothing()
    {
        await SignInWithGameAsync(pictures: TestPictures.Green);
        var pictures = new ItemPicturesElement(await OpenFormAsync());

        await pictures.AddFromUrlButton.ClickAsync();
        await Expect(pictures.UrlDialog.Button("Add")).ToBeDisabledAsync();
        await pictures.UrlDialog.FillAsync("URL of the picture", FakePictureDownloadService.PictureUrl);
        await pictures.UrlDialog.ConfirmAsync("Cancel");

        await Expect(pictures.AddFromUrlButton).ToBeEnabledAsync();
        await Expect(pictures.All).ToHaveCountAsync(1);
    }
}
