namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>How saving a form went.</summary>
public enum SaveResult
{
    /// <summary>Everything is saved.</summary>
    Saved,

    /// <summary>The item is saved, but not everything about its pictures. Saving again does what is left.</summary>
    PicturesLeft,

    /// <summary>The item was deleted in the meantime, so it can't be saved any more.</summary>
    Gone,

    /// <summary>Nothing is saved.</summary>
    Failed
}
