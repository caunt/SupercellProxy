using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>A reward of one County Fair day, paid when the day's ribbons reach its threshold (native item, load 0x1005fed34).</summary>
public sealed record CountyFairDayRewardSnapshot
{
    /// <summary>Gets or sets the reward item.</summary>
    /// <value>A data global id, saved as <c>data</c>.</value>
    [JsonPropertyName("data")]
    public int Data { get; init; }

    /// <summary>Gets or sets how many of the item the reward gives.</summary>
    /// <value>The <c>amount</c>.</value>
    [JsonPropertyName("amount")]
    public int Amount { get; init; }

    /// <summary>Gets or sets the ribbons the day needs for the reward.</summary>
    /// <value>The <c>ribbonThreshold</c>.</value>
    [JsonPropertyName("ribbonThreshold")]
    public int RibbonThreshold { get; init; }

    /// <summary>Gets or sets the seed passed with the grant.</summary>
    /// <value>The <c>rewardSeed</c>; 0 when the save has none.</value>
    [JsonPropertyName("rewardSeed")]
    public int RewardSeed { get; init; }

    /// <summary>Gets or sets whether the reward was paid.</summary>
    /// <value><see langword="true"/> if the saved <c>claimed</c> flag marks it paid; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("claimed")]
    public bool Claimed { get; init; }
}
