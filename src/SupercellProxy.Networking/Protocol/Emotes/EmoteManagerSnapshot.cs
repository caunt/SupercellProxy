using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Emotes;

/// <summary>Contains emote state that participates in home creation gates.</summary>
public sealed record EmoteManagerSnapshot
{
    /// <summary>Gets or sets every emote the player has unlocked, each once, oldest first. The emote menu shows a "new" badge on the last newBadgeCount entries.</summary>
    /// <value>Emote ids saved as <c>newestEmotes</c>, in saved order; empty by default.</value>
    [JsonPropertyName("newestEmotes")]
    public ImmutableArray<int> UnlockedEmoteIds { get; init; } = [];
}
