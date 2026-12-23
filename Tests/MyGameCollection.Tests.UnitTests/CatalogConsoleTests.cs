using MyGameCollection.Presentation.BlazorWasm.Models.Catalog;

namespace MyGameCollection.Tests.UnitTests;

public class CatalogConsoleTests
{
    private static readonly CatalogConsole PlayStation5 = Console("PlayStation 5", "Initial version", "PlayStation 5 Slim", "PlayStation 5 Pro");

    [Theory]
    [InlineData("PlayStation 5 Pro", "PlayStation 5", "Pro")]
    [InlineData("PlayStation 5 Pro", "PS5", "Pro")]
    [InlineData("Super Nintendo (original European version)", "Super Nintendo", "original European version")]
    [InlineData("Slim", "PlayStation 5", "Slim")]
    [InlineData("Initial version", "PlayStation 5", null)]
    public void ModelNameOf_LeavesOutTheNameOfTheConsole(string versionName, string consoleName, string? expected)
    {
        var console = Console("PlayStation 5", versionName);

        console.ModelNameOf(console.Versions[0], consoleName).Should().Be(expected);
    }

    [Theory]
    [InlineData("Pro", "PlayStation 5 Pro")]
    [InlineData(" slim ", "PlayStation 5 Slim")]
    [InlineData(null, "Initial version")]
    [InlineData("", "Initial version")]
    public void FindVersion_GoesByTheModelText(string? model, string expected) =>
        PlayStation5.FindVersion(model, "PlayStation 5")!.Name.Should().Be(expected);

    [Fact]
    public void FindVersion_IsEmpty_WhenTheModelIsNotInTheCatalog() =>
        PlayStation5.FindVersion("CFI-1216A", "PlayStation 5").Should().BeNull();

    [Fact]
    public void FindVersion_IsEmpty_WithoutAModel_WhenThereIsNoInitialVersion() =>
        Console("Wii", "Wii Mini", "Wii Family Edition").FindVersion(null, "Wii").Should().BeNull();

    [Fact]
    public void FindVersion_IsTheOnlyVersion_WhateverTheModel() =>
        Console("GameCube", "Initial version").FindVersion("DOL-101", "GameCube")!.Name.Should().Be("Initial version");

    private static CatalogConsole Console(string name, params string[] versions) => new()
    {
        Id = 1,
        Name = name,
        Versions = versions.Select((version, index) => new CatalogConsoleVersion { Id = index + 1, Name = version }).ToList()
    };
}
