using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Popups;

/// <summary>The loading screen art a live event of type 49 replaces the default loading screen with.</summary>
public sealed record LoadingScreenEventDefinition
{
    /// <summary>The live event type of a loading screen event.</summary>
    public const int EventType = 49;

    /// <summary>Gets or sets the loading screen art.</summary>
    /// <value>The <c>CustomUI</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("CustomUI")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? CustomArt { get; init; }
}
