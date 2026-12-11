using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Rewards;

/// <summary>One reward in the Farm Pass leftover chest. The reward object itself (<c>reward</c>) has not been seen in a save yet.</summary>
public sealed record FarmPassLeftoverChestEntrySnapshot
{
    /// <summary>Gets or sets a value indicating whether the reward was given.</summary>
    /// <value><see langword="true"/> if the reward was collected (saved as <c>rewardCollected</c>); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("rewardCollected")]
    public bool RewardCollected { get; init; }

    /// <summary>Gets or sets a value indicating whether the reward came from the bought track.</summary>
    /// <value><see langword="true"/> if the reward is a premium one (saved as <c>paid</c>); otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("paid")]
    public bool Paid { get; init; }

    /// <summary>Gets or sets the seed a decision box reward opens with.</summary>
    /// <value>The seed saved as <c>rewardSeed</c>: the season's event id, the track and the level mixed together.</value>
    [JsonPropertyName("rewardSeed")]
    public int RewardSeed { get; init; }
}
