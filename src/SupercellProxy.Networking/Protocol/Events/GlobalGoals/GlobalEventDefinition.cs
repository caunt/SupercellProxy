using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.GlobalGoals;

/// <summary>Contains the part of a global event's document that sets the player's point thresholds and their rewards.</summary>
public sealed record GlobalEventDefinition
{
    /// <summary>Gets or sets the event's goals.</summary>
    /// <value>The <c>globalGoals</c> object; <see langword="null"/> for an event that is not a global event.</value>
    [JsonPropertyName("globalGoals")]
    public GlobalEventGoals? Goals { get; init; }
}
