namespace MyGameCollection.Presentation.BlazorWasm.Models;

/// <summary>A picture chosen for an item that is not saved yet.</summary>
/// <param name="Name">The name of its file.</param>
/// <param name="Content">The picture itself, already made smaller.</param>
/// <param name="Url">Shows the picture in this browser, for as long as the item's form is open.</param>
public sealed record NewPicture(string Name, byte[] Content, string Url);
