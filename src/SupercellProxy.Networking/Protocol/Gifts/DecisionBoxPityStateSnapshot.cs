using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Gifts;

/// <summary>The rewards one decision box has already paid, which its pity rule keeps from repeating.</summary>
public sealed record DecisionBoxPityStateSnapshot
{
    /// <summary>Gets or sets the decision box.</summary>
    /// <value>The box's data id, saved as <c>GlobalId</c>.</value>
    [JsonPropertyName("GlobalId")]
    public int BoxGlobalId { get; init; }

    /// <summary>Gets or sets the rewards the box has paid.</summary>
    /// <value>Reward data ids saved as <c>ClaimedRewards</c>; empty when none.</value>
    [JsonPropertyName("ClaimedRewards")]
    public ImmutableArray<int> ClaimedRewards { get; init; } = [];
}
