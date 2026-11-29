namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>How long players took to finish a game.</summary>
public record TimeToBeatResponse
{
    public TimeSpan? Rushed { get; init; }
    public TimeSpan? Normal { get; init; }
    public TimeSpan? Completionist { get; init; }
    /// <summary>How many players reported their time.</summary>
    public int Count { get; init; }
}
