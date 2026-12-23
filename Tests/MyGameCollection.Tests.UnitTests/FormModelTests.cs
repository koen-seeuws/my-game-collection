using System.ComponentModel.DataAnnotations;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.Contracts;

namespace MyGameCollection.Tests.UnitTests;

public class FormModelTests
{
    [Fact]
    public void ClearingTheReleaseMonth_ClearsTheDay()
    {
        var form = new GameFormModel { Title = "Celeste", Platform = "Nintendo Switch", ReleaseDate = new ReleaseDateDto(2018, 1, 25) };

        form.ReleaseMonth = null;

        form.ReleaseDay.Should().BeNull();
        form.ReleaseDate.Should().Be(new ReleaseDateDto(2018));
        Problems(form).Should().BeEmpty();
    }

    [Fact]
    public void ChangingTheReleaseMonth_KeepsTheDay()
    {
        var form = new GameFormModel { ReleaseDate = new ReleaseDateDto(2018, 1, 25) };

        form.ReleaseMonth = 2;

        form.ReleaseDate.Should().Be(new ReleaseDateDto(2018, 2, 25));
    }

    [Fact]
    public void ConsoleWithoutAName_NamesTheFieldLikeTheForm() =>
        Problems(new ConsoleFormModel { Manufacturer = "Nintendo" }).Should().Equal("The System field is required.");

    public static TheoryData<object> FormsWithAPriceOutOfRange => new()
    {
        new GameFormModel { Title = "Celeste", Platform = "Nintendo Switch", PurchasePrice = -1 },
        new ConsoleFormModel { Name = "Nintendo 64", Manufacturer = "Nintendo", PurchasePrice = -1 },
        new AccessoryFormModel { Name = "Rumble Pak", Platform = "Nintendo 64", PurchasePrice = -1 },
        new AddOnFormModel { Title = "Farewell", PurchasePrice = -1 },
        new AcquireFormModel { PurchasePrice = -1 }
    };

    [Theory]
    [MemberData(nameof(FormsWithAPriceOutOfRange))]
    public void PriceOutOfRange_NamesTheFieldLikeTheForm(object form) =>
        Problems(form).Should().Equal("The field Price paid must be between 0 and 1000000.");

    [Fact]
    public void ReleaseDateOutOfRange_NamesTheFieldsLikeTheForm()
    {
        var form = new GameFormModel { Title = "Celeste", Platform = "Nintendo Switch", ReleaseYear = 1949, ReleaseMonth = 1, ReleaseDay = 32 };

        Problems(form).Should().BeEquivalentTo(
            "The field Release year must be between 1950 and 2100.",
            "The field Day must be between 1 and 31.");
    }

    private static IEnumerable<string?> Problems(object form)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(form, new ValidationContext(form), results, validateAllProperties: true);
        return results.Select(result => result.ErrorMessage);
    }
}
