using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

public sealed class ThumbnailTests(TestEnvironment environment) : PicturesTest(environment)
{
    [Fact]
    public async Task ChooseThumbnail_AnotherPicture_ShowsItOnTheCard()
    {
        var user = await SignInWithGameAsync(pictures: [TestPictures.Green, TestPictures.Blue]);
        var form = await OpenFormAsync();
        await Thumbnail.ExpectToShowAsync(TestPictures.Green);
        var pictures = new ItemPicturesElement(form);
        await pictures.ExpectThumbnailAsync(PictureNames.First);

        await pictures.ThumbnailButton(PictureNames.Second).ClickAsync();
        await pictures.ExpectThumbnailAsync(PictureNames.Second);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Blue);
        var game = await user.GetGameAsync(Title);
        game.ThumbnailPictureKey.Should().Be(game.PictureKeys[1]);
    }

    [Fact]
    public async Task ChooseThumbnail_ANewPicture_ShowsItOnTheCard()
    {
        await SignInWithGameAsync(pictures: TestPictures.Green);
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.AddAsync(BlueFile);
        await pictures.ThumbnailButton(PictureNames.Second).ClickAsync();
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Blue);
    }

    [Fact]
    public async Task ChooseThumbnail_Cancelled_KeepsTheOldOne()
    {
        var user = await SignInWithGameAsync(pictures: [TestPictures.Green, TestPictures.Blue]);
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.ThumbnailButton(PictureNames.Second).ClickAsync();
        await pictures.ExpectThumbnailAsync(PictureNames.Second);
        await form.ConfirmAsync("Cancel");

        await Thumbnail.ExpectToShowAsync(TestPictures.Green);
        (await user.GetGameAsync(Title)).ThumbnailPictureKey.Should().BeNull();
    }

    [Fact]
    public async Task IgdbPicture_StaysTheThumbnail_WhenAPictureIsAdded()
    {
        var user = await SignInWithGameAsync(IgdbUrl);
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.AddAsync(GreenFile);
        await Expect(pictures.All).ToHaveCountAsync(2);
        await pictures.ExpectThumbnailAsync(PictureNames.Igdb);
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' updated.");
        (await user.GetGameAsync(Title)).Should().BeEquivalentTo(new { ThumbnailUrl = IgdbUrl, ThumbnailPictureKey = (Guid?)null });
        await App.OpenAsync("/games");
        await Thumbnail.ExpectToShowUrlAsync(IgdbUrl);
    }

    [Fact]
    public async Task ChooseThumbnail_BetweenIgdbAndOwnPicture_SwitchesBothWays()
    {
        var user = await SignInWithGameAsync(IgdbUrl, TestPictures.Green);

        await ChooseThumbnailAsync(PictureNames.First);
        await Thumbnail.ExpectToShowAsync(TestPictures.Green);

        await ChooseThumbnailAsync(PictureNames.Igdb);
        await Thumbnail.ExpectToShowUrlAsync(IgdbUrl);
        (await user.GetGameAsync(Title)).PictureKeys.Should().ContainSingle();
    }

    [Fact]
    public async Task DeleteIgdbPicture_MakesTheFirstOwnPictureTheThumbnail()
    {
        var user = await SignInWithGameAsync(IgdbUrl, TestPictures.Green, TestPictures.Blue);
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.DeleteButton(PictureNames.Igdb).ClickAsync();
        var question = App.Dialog("Delete");
        await Expect(question.Root).ToContainTextAsync(
            "Are you sure you want to delete the IGDB picture? To get it back, look the item up on IGDB again.");
        await question.ConfirmAsync("Delete");
        await pictures.ExpectThumbnailAsync(PictureNames.First);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Green);
        (await user.GetGameAsync(Title)).ThumbnailUrl.Should().BeNull();
    }

    private async Task ChooseThumbnailAsync(string picture)
    {
        var form = await OpenFormAsync();
        await new ItemPicturesElement(form).ThumbnailButton(picture).ClickAsync();
        await form.SaveAsync();
    }
}
