using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Rewards;

/// <summary>How the rewards of one Farm Pass level are drawn.</summary>
public sealed record FarmPassRewardAnimationSetDefinition
{
    /// <summary>Gets or sets one entry per drawn reward.</summary>
    /// <value>The <c>rewardAnimationData</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardAnimationData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<FarmPassRewardAnimationDefinition>? Rewards { get; init; }
}
