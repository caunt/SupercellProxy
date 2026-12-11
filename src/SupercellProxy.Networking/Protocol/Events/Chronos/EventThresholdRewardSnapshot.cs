using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>Represents one threshold reward a global event saved for the player when it started.</summary>
public sealed record EventThresholdRewardSnapshot
{
    /// <summary>Gets or sets the rewarded item's global id.</summary>
    /// <value>The data id saved as <c>ID</c>; 0 when no reward could be rolled for the threshold.</value>
    [JsonPropertyName("ID")]
    public int GlobalId { get; init; }

    /// <summary>Gets or sets how many of the item the threshold pays.</summary>
    /// <value>The amount saved as <c>Value</c>, already scaled when the reward was rolled.</value>
    [JsonPropertyName("Value")]
    public int Amount { get; init; }
}
