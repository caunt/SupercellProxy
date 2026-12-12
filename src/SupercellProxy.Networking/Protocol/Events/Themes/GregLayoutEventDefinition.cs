using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Themes;

/// <summary>The farm and town layouts a live event of type 4 gives Greg, the neighbour whose farm the player can visit.</summary>
public sealed record GregLayoutEventDefinition
{
    /// <summary>The live event type of a Greg layout event.</summary>
    public const int EventType = 4;

    /// <summary>Gets or sets Greg's farm layout.</summary>
    /// <value>The <c>farmData</c> file; <see langword="null"/> when the event leaves the farm as it is.</value>
    [JsonPropertyName("farmData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GregLayoutFileDefinition? Farm { get; init; }

    /// <summary>Gets or sets Greg's town layout.</summary>
    /// <value>The <c>townData</c> file; <see langword="null"/> when the event leaves the town as it is.</value>
    [JsonPropertyName("townData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GregLayoutFileDefinition? Town { get; init; }
}
