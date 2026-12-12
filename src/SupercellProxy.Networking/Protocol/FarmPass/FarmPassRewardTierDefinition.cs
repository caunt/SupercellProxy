using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.FarmPass.Rewards;

namespace SupercellProxy.Networking.Protocol.FarmPass;

/// <summary>One level of a Farm Pass season: the season points that reach it and what it rewards.</summary>
public sealed record FarmPassRewardTierDefinition
{
    /// <summary>Gets or sets the total season points at which the level is reached.</summary>
    /// <value>A cumulative point total counted from the season start, read from <c>farmPoints</c>.</value>
    [JsonPropertyName("farmPoints")]
    public int FarmPoints { get; init; }

    /// <summary>Gets or sets the baby pets every player gets at this level.</summary>
    /// <value>Groups of baby pet rewards named by row; empty when the free track has no baby pet here.</value>
    [JsonPropertyName("freeBabyPetRewards")]
    public ImmutableArray<FarmPassRewardGroupDefinition> FreeBabyPetRewards { get; init; } = [];

    /// <summary>Gets or sets the rewards every player gets at this level.</summary>
    /// <value>Alternative reward groups for the free track; empty by default.</value>
    [JsonPropertyName("freeRewards")]
    public ImmutableArray<FarmPassRewardGroupDefinition> FreeRewards { get; init; } = [];

    /// <summary>Gets or sets the baby pets only players who bought the premium pass get at this level.</summary>
    /// <value>Groups of baby pet rewards named by row; empty when the premium track has no baby pet here.</value>
    [JsonPropertyName("premiumBabyPetRewards")]
    public ImmutableArray<FarmPassRewardGroupDefinition> PremiumBabyPetRewards { get; init; } = [];

    /// <summary>Gets or sets the rewards only players who bought the premium pass get at this level.</summary>
    /// <value>Alternative reward groups for the premium track; empty by default.</value>
    [JsonPropertyName("premiumRewards")]
    public ImmutableArray<FarmPassRewardGroupDefinition> PremiumRewards { get; init; } = [];

    /// <summary>Gets or sets how the level's rewards are drawn on the pass road.</summary>
    /// <value>The <c>rewardAnimationDatas</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardAnimationDatas")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<FarmPassRewardAnimationSetDefinition>? RewardAnimations { get; init; }

    /// <summary>Gets or sets how the level's shop rewards are drawn.</summary>
    /// <value>The <c>shopRewardAnimationDatas</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("shopRewardAnimationDatas")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<FarmPassRewardAnimationSetDefinition>? ShopRewardAnimations { get; init; }
}
