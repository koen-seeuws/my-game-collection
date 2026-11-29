using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Shared;

public partial class GameCardGrid
{
    [Parameter, EditorRequired] public IEnumerable<GetMyGamesResponse> Games { get; set; } = [];

    [Parameter] public EventCallback<GetMyGamesResponse> OnOpen { get; set; }
    [Parameter] public EventCallback<GetMyGamesResponse> OnDelete { get; set; }
    [Parameter] public EventCallback<GetMyGamesResponse> OnAcquire { get; set; }

    /// <summary>"Platform · Edition · Year", leaving out what is unknown.</summary>
    public static string Subtitle(GetMyGamesResponse game) =>
        string.Join(" · ", new[] { game.Platform, game.Edition, game.ReleaseDate?.Year.ToString() }
            .Where(part => !string.IsNullOrWhiteSpace(part)));
}
