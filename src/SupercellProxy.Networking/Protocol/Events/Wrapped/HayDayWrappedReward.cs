using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Wrapped;

/// <summary>A Hay Day Wrapped reward for one archetype (native parser 0x1005ca7b0).</summary>
public sealed record HayDayWrappedReward
{
    /// <summary>Gets or sets the archetype the reward is for.</summary>
    /// <value>The <c>archetype</c> name the client reports.</value>
    [JsonPropertyName("archetype")]
    public string? Archetype { get; init; }

    /// <summary>Gets or sets the reward's name.</summary>
    /// <value>The <c>reward</c>, a data row name such as an item or money row.</value>
    [JsonPropertyName("reward")]
    public string? Reward { get; init; }

    /// <summary>Gets or sets how many of the reward are given.</summary>
    /// <value>The <c>rewardAmount</c>, before native's reward scaling.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }
}
