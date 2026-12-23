using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

public sealed class AddPicturesTests(TestEnvironment environment) : PicturesTest(environment)
{
    [Fact]
    public async Task AddPictures_SeveralAtOnce_ShowsThemInOrder()
    {
        await SignInWithGameAsync();
        var form = await OpenFormAsync();

        await new ItemPicturesElement(form).AddAsync(GreenFile, BlueFile);
        await Expect(new ItemPicturesElement(form).All).ToHaveCountAsync(2);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Green);
        var pictures = new ItemPicturesElement(await App.OpenDetailsAsync(Title));
        await Expect(pictures.All).ToHaveCountAsync(2);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Green);
        await pictures.Image(PictureNames.Second).ExpectToShowAsync(TestPictures.Blue);
    }

    [Theory]
    [InlineData("/games", "Add game", "Title", "Platform")]
    [InlineData("/consoles", "Add console", "System", "Manufacturer")]
    [InlineData("/accessories", "Add accessory", "Name", "Manufacturer")]
    public async Task AddPicture_ToANewItem_IsItsThumbnail(string page, string addButton, string nameLabel, string otherLabel)
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync(page, addButton);
        await form.FillAsync(nameLabel, "Something new");
        await form.FillAsync(otherLabel, "Nintendo");

        await new ItemPicturesElement(form).AddAsync(GreenFile);
        await form.SaveAsync();

        await App.Item("Something new").Picture.ExpectToShowAsync(TestPictures.Green);
    }

    [Fact]
    public async Task AddPicture_ToAConsoleWithPictures_KeepsTheOthers()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("GameCube"), TestPictures.Green);
        await App.OpenAsync("/consoles");
        var form = await App.OpenEditFormAsync("GameCube");

        await new ItemPicturesElement(form).AddAsync(BlueFile);
        await form.SaveAsync();

        await App.ExpectMessageAsync("'GameCube' updated.");
        (await user.GetConsoleAsync("GameCube")).PictureKeys.Should().HaveCount(2);
        await App.OpenAsync("/consoles");
        await App.Item("GameCube").Picture.ExpectToShowAsync(TestPictures.Green);
    }

    [Fact]
    public async Task TakePicture_AddsIt()
    {
        await SignInWithGameAsync();
        var form = await OpenFormAsync();

        await new ItemPicturesElement(form).TakeAsync(BlueFile);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Blue);
    }

    [Fact]
    public async Task AddPicture_NotSavedYet_IsOnlyInTheForm()
    {
        var user = await SignInWithGameAsync();
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.AddAsync(GreenFile);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Green);

        (await user.GetGameAsync(Title)).PictureKeys.Should().BeEmpty();
        await form.ConfirmAsync("Cancel");
        await Expect(App.Item(Title).Root).ToBeVisibleAsync();
        await Expect(Thumbnail).ToHaveCountAsync(0);
        (await user.GetGameAsync(Title)).PictureKeys.Should().BeEmpty();
    }

    [Fact]
    public async Task AddPictures_WithAFileThatIsNoPicture_AddsTheOthers()
    {
        await SignInWithGameAsync();
        var pictures = new ItemPicturesElement(await OpenFormAsync());

        await pictures.AddAsync(TestPictures.File("notes.png", "Not a picture."u8.ToArray()), BlueFile);

        await App.ExpectMessageAsync("'notes.png' could not be read as a picture. Try a JPEG or PNG.");
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Blue);
        await Expect(pictures.All).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task AddPictures_MoreThanFit_AddsTheFirstOnes()
    {
        await SignInWithGameAsync(pictures: Enumerable.Repeat(TestPictures.Red, CollectionItemLimits.MaxPictures - 2));
        var pictures = new ItemPicturesElement(await OpenFormAsync());

        await pictures.AddAsync(BlueFile, GreenFile, BlueFile);

        await App.ExpectMessageAsync("An item can have 20 pictures: only the first 2 are added.");
        await pictures.Image("own picture 20").ExpectToShowAsync(TestPictures.Green);
        await Expect(pictures.All).ToHaveCountAsync(20);
    }

    [Fact]
    public async Task AddPictures_AtTheMaximum_IsPossibleAgainAfterDeletingOne()
    {
        await SignInWithGameAsync(pictures: Enumerable.Repeat(TestPictures.Red, CollectionItemLimits.MaxPictures));
        var form = await OpenFormAsync();
        var pictures = new ItemPicturesElement(form);
        await Expect(form.Root.GetByText("That is the most pictures one item can have (20). Delete one to add another.")).ToBeVisibleAsync();
        await Expect(pictures.AddPicturesButton).ToBeHiddenAsync();

        await pictures.DeleteAsync(PictureNames.First);

        await Expect(pictures.AddPicturesButton).ToBeVisibleAsync();
        await Expect(pictures.All).ToHaveCountAsync(19);
    }

    [Fact]
    public async Task AddPictures_WhenOneFits_AddsTheFirst()
    {
        await SignInWithGameAsync(pictures: Enumerable.Repeat(TestPictures.Red, CollectionItemLimits.MaxPictures - 1));
        var pictures = new ItemPicturesElement(await OpenFormAsync());

        await pictures.AddAsync(BlueFile, GreenFile);

        await App.ExpectMessageAsync("An item can have 20 pictures: only the first one is added.");
        await pictures.Image("own picture 20").ExpectToShowAsync(TestPictures.Blue);
        await Expect(pictures.All).ToHaveCountAsync(20);
    }
}
