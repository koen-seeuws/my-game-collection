using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

/// <summary>A copy of an item gets its own copies of the owner's pictures.</summary>
public sealed class DuplicatePicturesTests(TestEnvironment environment) : PicturesTest(environment)
{
    private const string Copy = "Celeste for Luigi";

    [Fact]
    public async Task Duplicate_CopiesThePictures_WhichStayWhenTheOriginalIsDeleted()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game(Title) with { ThumbnailUrl = IgdbUrl, ThumbnailPictureIndex = 1 }, TestPictures.Green, TestPictures.Blue);
        var form = await OpenDuplicateFormAsync();
        var pictures = new ItemPicturesElement(form);
        await Expect(pictures.All).ToHaveCountAsync(3);
        await pictures.Image(PictureNames.Igdb).ExpectToShowUrlAsync(IgdbUrl);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Green);
        await pictures.Image(PictureNames.Second).ExpectToShowAsync(TestPictures.Blue);
        await pictures.ExpectThumbnailAsync(PictureNames.Second);
        await form.SaveAsync();
        await App.ExpectMessageAsync($"'{Copy}' added.");

        await user.DeleteGameAsync(Title);
        await App.OpenAsync("/games");

        await App.Item(Copy).Picture.ExpectToShowAsync(TestPictures.Blue);
        pictures = new ItemPicturesElement(await App.OpenDetailsAsync(Copy));
        await Expect(pictures.All).ToHaveCountAsync(3);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Green);
        await pictures.Image(PictureNames.Second).ExpectToShowAsync(TestPictures.Blue);
    }

    [Theory]
    [InlineData("/consoles", "console", "System")]
    [InlineData("/accessories", "accessory", "Name")]
    public async Task Duplicate_AConsoleOrAccessory_CopiesItsPicture(string page, string kind, string nameLabel)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console(Title), TestPictures.Green);
        await user.AddAsync(Items.Accessory(Title), TestPictures.Green);
        await App.OpenAsync(page);

        var form = await App.OpenDuplicateFormAsync(Title, kind);
        await form.FillAsync(nameLabel, Copy);
        await form.SaveAsync();

        await App.Item(Copy).Picture.ExpectToShowAsync(TestPictures.Green);
    }

    [Fact]
    public async Task CopiedPictures_CanBeChangedInTheForm_WithoutChangingTheOriginal()
    {
        var user = await SignInWithGameAsync(pictures: [TestPictures.Green, TestPictures.Blue]);
        var original = await user.GetGameAsync(Title);
        var form = await OpenDuplicateFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.DeleteAsync(PictureNames.First);
        await pictures.AddAsync(GreenFile);
        await Expect(pictures.All).ToHaveCountAsync(2);
        await pictures.EnlargeButton(PictureNames.First).ClickAsync();
        await Enlarged.Carousel.ImageInView.ExpectToShowAsync(TestPictures.Blue);
        await Page.Keyboard.PressAsync("Escape");
        await Expect(Enlarged.Root).ToBeHiddenAsync();
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Blue);
        await form.SaveAsync();

        await App.Item(Copy).Picture.ExpectToShowAsync(TestPictures.Blue);
        (await user.GetGameAsync(Copy)).PictureKeys.Should().HaveCount(2).And.NotIntersectWith(original.PictureKeys);
        (await user.GetGameAsync(Title)).Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task Duplicate_WithAPictureThatCanNotBeDownloaded_CopiesTheOthersAndSaysSo()
    {
        var user = await SignInWithGameAsync(pictures: [TestPictures.Green, TestPictures.Blue]);
        var original = await user.GetGameAsync(Title);
        await Page.RouteAsync($"**/api/pictures/**/{original.PictureKeys[0]}", route => route.AbortAsync());

        var form = await OpenDuplicateFormAsync();

        await App.ExpectMessageAsync("1 picture could not be copied. Everything else is filled in.");
        var pictures = new ItemPicturesElement(form);
        await Expect(pictures.All).ToHaveCountAsync(1);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Blue);
        await form.SaveAsync();
        await App.Item(Copy).Picture.ExpectToShowAsync(TestPictures.Blue);
    }

    [Fact]
    public async Task Duplicate_WhileThePicturesDownload_CanNotBePressedAgain()
    {
        await SignInWithGameAsync(pictures: TestPictures.Green);
        var details = await OpenDetailsAsync();
        var download = await HoldDownloadsAsync();

        await details.Button("Duplicate").ClickAsync();
        await Expect(details.Button("Duplicate")).ToBeDisabledAsync();
        await Expect(details.Button("Duplicate")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Enter");
        download.SetResult();

        await Expect(App.Dialog("Duplicate game").Root).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task Duplicate_ClosingTheDetailsWhileThePicturesDownload_StopsIt()
    {
        await SignInWithGameAsync(pictures: TestPictures.Green);
        var details = await OpenDetailsAsync();
        var download = await HoldDownloadsAsync();

        await details.Button("Duplicate").ClickAsync();
        await Expect(details.Button("Duplicate")).ToBeDisabledAsync();
        await details.ConfirmAsync("Close");
        download.SetResult();

        // If the form of the copy opened after all, there would be two dialogs.
        await App.Button("Add game").ClickAsync();
        await Expect(App.Dialog("Add game").Root).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task Duplicate_AddingAnAddOnWhileThePicturesDownload_StopsIt()
    {
        await SignInWithGameAsync(pictures: TestPictures.Green);
        var details = await OpenDetailsAsync();
        var download = await HoldDownloadsAsync();

        await details.Button("Duplicate").ClickAsync();
        await details.Button("Add DLC or expansion").ClickAsync();
        await Expect(App.Dialog($"Add-on for {Title}").Root).ToBeVisibleAsync();
        await Expect(details.Button("Duplicate")).ToBeEnabledAsync();
        download.SetResult();

        await App.Dialog($"Add-on for {Title}").ConfirmAsync("Cancel");
        await details.ConfirmAsync("Duplicate");
        await Expect(App.Dialog("Duplicate game").Root).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(1);
    }

    /// <summary>Opens the form of a copy of the game, and gives the copy a name of its own.</summary>
    private async Task<DialogElement> OpenDuplicateFormAsync()
    {
        await App.OpenAsync("/games");
        var form = await App.OpenDuplicateFormAsync(Title, "game");
        await form.FillAsync("Title", Copy);
        return form;
    }

    /// <summary>Keeps pictures from being downloaded from now on, until the result is set.</summary>
    private async Task<TaskCompletionSource> HoldDownloadsAsync()
    {
        var release = new TaskCompletionSource();
        await Page.RouteAsync("**/api/pictures/**", async route =>
        {
            await release.Task;
            await route.ContinueAsync();
        });
        return release;
    }
}
