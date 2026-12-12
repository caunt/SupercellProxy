using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Rewards;

/// <summary>How one Farm Pass reward is animated on the pass road or in the shop.</summary>
public sealed record FarmPassRewardAnimationSnapshot
{
    /// <summary>Gets or sets a value indicating whether the animation plays.</summary>
    /// <value><see langword="true"/> if the animation plays, saved as <c>enabled</c>; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }

    /// <summary>Gets or sets the reward the animation shows.</summary>
    /// <value>The reward's data id, saved as <c>farmPassReward</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("farmPassReward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FarmPassRewardGlobalId { get; init; }

    /// <summary>Gets or sets the horizontal offset of the animation.</summary>
    /// <value>The offset saved as <c>offsetX</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("offsetX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? OffsetX { get; init; }

    /// <summary>Gets or sets the vertical offset of the animation.</summary>
    /// <value>The offset saved as <c>offsetY</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("offsetY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? OffsetY { get; init; }

    /// <summary>Gets or sets the scale of the animation, in percent.</summary>
    /// <value>The scale saved as <c>scale</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("scale")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Scale { get; init; }

    /// <summary>Gets or sets the horizontal offset of the animation on phones.</summary>
    /// <value>The offset saved as <c>mobileOffsetX</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("mobileOffsetX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MobileOffsetX { get; init; }

    /// <summary>Gets or sets the vertical offset of the animation on phones.</summary>
    /// <value>The offset saved as <c>mobileOffsetY</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("mobileOffsetY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MobileOffsetY { get; init; }

    /// <summary>Gets or sets the scale of the animation on phones, in percent.</summary>
    /// <value>The scale saved as <c>mobileScale</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("mobileScale")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MobileScale { get; init; }
}
