using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Rewards;

/// <summary>How one reward of a Farm Pass level is drawn on the pass road, as the event defines it.</summary>
public sealed record FarmPassRewardAnimationDefinition
{
    /// <summary>Gets or sets whether the reward is drawn.</summary>
    /// <value>The <c>enabled</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enabled { get; init; }

    /// <summary>Gets or sets the horizontal offset on mobile screens.</summary>
    /// <value>The <c>mobileOffsetX</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("mobileOffsetX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MobileOffsetX { get; init; }

    /// <summary>Gets or sets the vertical offset on mobile screens.</summary>
    /// <value>The <c>mobileOffsetY</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("mobileOffsetY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MobileOffsetY { get; init; }

    /// <summary>Gets or sets the scale percentage on mobile screens.</summary>
    /// <value>The <c>mobileScale</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("mobileScale")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MobileScale { get; init; }

    /// <summary>Gets or sets the horizontal offset.</summary>
    /// <value>The <c>offsetX</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("offsetX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? OffsetX { get; init; }

    /// <summary>Gets or sets the vertical offset.</summary>
    /// <value>The <c>offsetY</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("offsetY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? OffsetY { get; init; }

    /// <summary>Gets or sets the reward drawn.</summary>
    /// <value>The <c>reward</c> name, which the save keeps as a Farm Pass reward id; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("reward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reward { get; init; }

    /// <summary>Gets or sets the scale percentage.</summary>
    /// <value>The <c>scale</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("scale")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Scale { get; init; }
}
