using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Shared;

public partial class GameCardGrid
{
    [Parameter, EditorRequired] public IEnumerable<GameResponse> Games { get; set; } = [];

    [Parameter] public EventCallback<GameResponse> OnOpen { get; set; }
    [Parameter] public EventCallback<GameResponse> OnDelete { get; set; }
    [Parameter] public EventCallback<GameResponse> OnAcquire { get; set; }

    /// <summary>"Platform · Edition · Year", leaving out what is unknown.</summary>
    public static string Subtitle(GameResponse game) =>
        string.Join(" · ", new[] { game.Platform, game.Edition, game.ReleaseDate?.Year.ToString() }
            .Where(part => !string.IsNullOrWhiteSpace(part)));
}
