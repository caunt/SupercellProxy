using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>A reward for completing the County Fair streak, with the fallback native gives when the reward cannot be received.</summary>
public sealed record CountyFairFinalRewardDefinition
{
    /// <summary>Gets or sets the reward's name.</summary>
    /// <value>The <c>reward</c>; an entry whose reward does not resolve is skipped.</value>
    [JsonPropertyName("reward")]
    public string? Reward { get; init; }

    /// <summary>Gets or sets how many of the reward are given.</summary>
    /// <value>The <c>rewardAmount</c>.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }

    /// <summary>Gets or sets the fallback reward's name.</summary>
    /// <value>The <c>rewardFallback</c>; <see langword="null"/> when there is none.</value>
    [JsonPropertyName("rewardFallback")]
    public string? RewardFallback { get; init; }

    /// <summary>Gets or sets how many of the fallback are given.</summary>
    /// <value>The <c>rewardFallbackAmount</c>.</value>
    [JsonPropertyName("rewardFallbackAmount")]
    public int RewardFallbackAmount { get; init; }
}
