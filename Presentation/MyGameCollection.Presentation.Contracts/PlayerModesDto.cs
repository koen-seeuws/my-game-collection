using System.Text.Json.Serialization;

namespace MyGameCollection.Presentation.Contracts;

/// <summary>How a game can be played: alone, together on one console, online.</summary>
public sealed record PlayerModesDto
{
    public bool SinglePlayer { get; init; }
    public bool Multiplayer { get; init; }

    /// <summary>How many can play together on one console; empty when unknown.</summary>
    public int? MaxLocalPlayers { get; init; }

    /// <summary>How many can play together online; empty when unknown.</summary>
    public int? MaxOnlinePlayers { get; init; }

    public bool CouchCoop { get; init; }
    public bool OnlineCoop { get; init; }
    public bool SplitScreen { get; init; }

    /// <summary>More than one can play on one console.</summary>
    [JsonIgnore]
    public bool HasLocalMultiplayer => MaxLocalPlayers > 1 || CouchCoop || SplitScreen;

    /// <summary>More than one can play online.</summary>
    [JsonIgnore]
    public bool HasOnlineMultiplayer => MaxOnlinePlayers > 1 || OnlineCoop;
}
