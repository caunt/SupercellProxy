using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.GlobalGoals;

/// <summary>Contains the part of a global event's document that sets the player's point thresholds and their rewards.</summary>
public sealed record GlobalEventDefinition
{
    /// <summary>Gets or sets the event's goals.</summary>
    /// <value>The <c>globalGoals</c> object; <see langword="null"/> for an event that is not a global event.</value>
    [JsonPropertyName("globalGoals")]
    public GlobalEventGoals? Goals { get; init; }

    /// <summary>Gets or sets the fish a global fishing event counts.</summary>
    /// <value>The <c>fish</c> fish names, such as <c>Fish_100</c>; <see langword="null"/> when the event counts no fish.</value>
    [JsonPropertyName("fish")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? Fish { get; init; }

    /// <summary>Gets or sets the texts and icon the event shows when its goal succeeds or fails.</summary>
    /// <value>The <c>globalUI</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("globalUI")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GlobalEventInterfaceDefinition? GlobalInterface { get; init; }
}
