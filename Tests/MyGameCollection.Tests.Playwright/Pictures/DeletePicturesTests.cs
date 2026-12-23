using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

public sealed class DeletePicturesTests(TestEnvironment environment) : PicturesTest(environment)
{
    [Fact]
    public async Task DeletePicture_ThatIsTheThumbnail_ShowsTheNextOne()
    {
        var user = await SignInWithGameAsync(pictures: [TestPictures.Green, TestPictures.Blue]);
        var keys = (await user.GetGameAsync(Title)).PictureKeys;
        var form = await OpenFormAsync();

        await new ItemPicturesElement(form).DeleteAsync(PictureNames.First);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Blue);
        (await user.GetGameAsync(Title)).PictureKeys.Should().Equal(keys[1]);
    }

    [Fact]
    public async Task DeletePicture_TheLastOneOfAnAccessory_LeavesItWithoutPicture()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("WaveBird"), TestPictures.Green);
        await App.OpenAsync("/accessories");
        await App.Item("WaveBird").Picture.ExpectToShowAsync(TestPictures.Green);
        var form = await App.OpenEditFormAsync("WaveBird");

        await new ItemPicturesElement(form).DeleteAsync(PictureNames.First);
        await form.SaveAsync();

        await App.ExpectMessageAsync("'WaveBird' updated.");
        await Expect(App.Item("WaveBird").Root).ToBeVisibleAsync();
        await Expect(App.Item("WaveBird").Picture).ToHaveCountAsync(0);
        (await user.GetAccessoryAsync("WaveBird")).PictureKeys.Should().BeEmpty();
    }

    [Fact]
    public async Task DeletePicture_NotConfirmed_KeepsIt()
    {
        await SignInWithGameAsync(pictures: [TestPictures.Green, TestPictures.Blue]);
        var pictures = new ItemPicturesElement(await OpenFormAsync());

        await pictures.DeleteButton(PictureNames.First).ClickAsync();
        var question = App.Dialog("Delete");
        await Expect(question.Root.GetByText("Are you sure you want to delete own picture 1?")).ToBeVisibleAsync();
        await question.ConfirmAsync("Cancel");

        await Expect(pictures.All).ToHaveCountAsync(2);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Green);
    }

    [Fact]
    public async Task ChangePictures_Cancelled_KeepsEverythingAsItWas()
    {
        var user = await SignInWithGameAsync(IgdbUrl, TestPictures.Green, TestPictures.Blue);
        var before = await user.GetGameAsync(Title);
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.DeleteAsync(PictureNames.Igdb);
        await pictures.DeleteAsync(PictureNames.First);
        await Expect(pictures.All).ToHaveCountAsync(1);
        await form.ConfirmAsync("Cancel");

        await Thumbnail.ExpectToShowUrlAsync(IgdbUrl);
        (await user.GetGameAsync(Title)).Should().BeEquivalentTo(before);
        var details = await App.OpenDetailsAsync(Title);
        await Expect(new ItemPicturesElement(details).All).ToHaveCountAsync(3);
    }
}
