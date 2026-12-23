namespace MyGameCollection.Presentation.BlazorWasm.Models;

/// <summary>One of the pictures of an item, as shown to its owner.</summary>
/// <param name="Key">The key of an own picture. Empty for the one at the item's thumbnail URL.</param>
/// <param name="Url">Where the picture is loaded from.</param>
/// <param name="Source">Where it comes from, in a word.</param>
/// <param name="Name">What to call it in a sentence, e.g. "your picture 2".</param>
public sealed record ShownPicture(Guid? Key, string Url, string Source, string Name);
