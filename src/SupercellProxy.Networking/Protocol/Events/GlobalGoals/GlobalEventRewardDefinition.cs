using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.GlobalGoals;

/// <summary>Represents one entry of a global event threshold's reward pool.</summary>
public sealed record GlobalEventRewardDefinition
{
    /// <summary>Gets or sets how many of the item the entry pays.</summary>
    /// <value>The amount read from <c>amount</c>.</value>
    [JsonPropertyName("amount")]
    public int Amount { get; init; }

    /// <summary>Gets or sets the rewarded item.</summary>
    /// <value>The data-table name read from <c>data</c>; empty by default.</value>
    [JsonPropertyName("data")]
    public string Data { get; init; } = string.Empty;

    /// <summary>Gets or sets the entry's weight in the pool.</summary>
    /// <value>The relative weight read from <c>probability</c>; an entry below 1 is left out of the draw.</value>
    [JsonPropertyName("probability")]
    public int Probability { get; init; }
}
