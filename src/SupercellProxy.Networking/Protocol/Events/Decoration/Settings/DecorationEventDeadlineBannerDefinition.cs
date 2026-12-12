using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Settings;

/// <summary>A banner that warns the player before the design submission deadline.</summary>
public sealed record DecorationEventDeadlineBannerDefinition
{
    /// <summary>Gets or sets how long before the deadline the banner shows.</summary>
    /// <value>The <c>Timer</c> in seconds.</value>
    [JsonPropertyName("Timer")]
    public int TimerSeconds { get; init; }
}
