using MyGameCollection.Presentation.Contracts;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Converts the values that the domain and the API contracts both know, each in their own type.</summary>
internal static class ValueMappings
{
    /// <summary>The enum value of the same name in <typeparamref name="TTo"/>; the contract enums copy the domain's.</summary>
    public static TTo Map<TTo>(this Enum value) where TTo : struct, Enum => Enum.Parse<TTo>(value.ToString());

    public static ReleaseDateDto ToDto(this Domain.ReleaseDate date) => new(date.Year, date.Month, date.Day);

    public static Domain.ReleaseDate ToDomain(this ReleaseDateDto date) => new(date.Year, date.Month, date.Day);

    public static PlayerModesDto ToDto(this Domain.PlayerModes players) => new()
    {
        SinglePlayer = players.SinglePlayer,
        Multiplayer = players.Multiplayer,
        MaxLocalPlayers = players.MaxLocalPlayers,
        MaxOnlinePlayers = players.MaxOnlinePlayers,
        CouchCoop = players.CouchCoop,
        OnlineCoop = players.OnlineCoop,
        SplitScreen = players.SplitScreen
    };

    public static Domain.PlayerModes ToDomain(this PlayerModesDto players) => new()
    {
        SinglePlayer = players.SinglePlayer,
        Multiplayer = players.Multiplayer,
        MaxLocalPlayers = players.MaxLocalPlayers,
        MaxOnlinePlayers = players.MaxOnlinePlayers,
        CouchCoop = players.CouchCoop,
        OnlineCoop = players.OnlineCoop,
        SplitScreen = players.SplitScreen
    };
}
