namespace MyGameCollection.Presentation.Contracts.Invites;

/// <summary>A new invite: its token goes into the link to send.</summary>
public record CreatedInviteResponse
{
    public required string Token { get; init; }
    public required DateTime ExpiresAt { get; init; }
}
