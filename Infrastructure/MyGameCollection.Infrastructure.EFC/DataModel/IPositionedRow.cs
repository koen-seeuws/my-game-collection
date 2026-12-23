namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>A row of something with its own domain key and a place in a list: an add-on of a game, or a picture of an item.</summary>
public interface IPositionedRow
{
    /// <summary>The domain key (unique).</summary>
    Guid Key { get; }

    /// <summary>The place in the list it belongs to.</summary>
    int Position { get; set; }
}
