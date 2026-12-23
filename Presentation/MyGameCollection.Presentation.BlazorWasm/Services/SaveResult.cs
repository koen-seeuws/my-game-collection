namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>How saving a form went.</summary>
public enum SaveResult
{
    /// <summary>Everything is saved.</summary>
    Saved,

    /// <summary>The item was deleted in the meantime, so it can't be saved any more.</summary>
    Gone,

    /// <summary>Nothing is saved: the item was changed in the meantime. It has to be opened again to see how.</summary>
    Outdated,

    /// <summary>Nothing is saved. It can be tried again.</summary>
    Failed
}
