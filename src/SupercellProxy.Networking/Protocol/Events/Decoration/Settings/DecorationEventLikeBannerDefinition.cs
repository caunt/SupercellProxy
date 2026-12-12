using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Settings;

/// <summary>One step of the banner that tells the player about new likes on their design.</summary>
public sealed record DecorationEventLikeBannerDefinition
{
    /// <summary>Gets or sets the wait before the banner can show again.</summary>
    /// <value>The <c>Cooldown</c> in seconds.</value>
    [JsonPropertyName("Cooldown")]
    public int CooldownSeconds { get; init; }
}
