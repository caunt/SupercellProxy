using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.GlobalGoals;

/// <summary>Contains a global event's community goal and the five point thresholds each player is paid for.</summary>
public sealed record GlobalEventGoals
{
    /// <summary>Gets or sets the community goal all players work towards together.</summary>
    /// <value>The summed points the event aims for, read from <c>goal</c>.</value>
    [JsonPropertyName("goal")]
    public long Goal { get; init; }

    /// <summary>Gets or sets the reward paid when the community goal is reached.</summary>
    /// <value>The data name read from <c>reward</c>; <see langword="null"/> when the document has none.</value>
    [JsonPropertyName("reward")]
    public string? Reward { get; init; }

    /// <summary>Gets or sets how many of <see cref="Reward"/> the community goal pays.</summary>
    /// <value>The amount read from <c>rewardAmount</c>.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }

    /// <summary>Gets or sets the threshold the community goal is shown against.</summary>
    /// <value>The index read from <c>thresholdIndex</c>.</value>
    [JsonPropertyName("thresholdIndex")]
    public int ThresholdIndex { get; init; }

    /// <summary>Gets or sets the first point threshold.</summary>
    /// <value>The <c>threshold1</c> object; <see langword="null"/> when the document leaves it out.</value>
    [JsonPropertyName("threshold1")]
    public GlobalEventThreshold? Threshold1 { get; init; }

    /// <summary>Gets or sets the second point threshold.</summary>
    /// <value>The <c>threshold2</c> object; <see langword="null"/> when the document leaves it out.</value>
    [JsonPropertyName("threshold2")]
    public GlobalEventThreshold? Threshold2 { get; init; }

    /// <summary>Gets or sets the third point threshold.</summary>
    /// <value>The <c>threshold3</c> object; <see langword="null"/> when the document leaves it out.</value>
    [JsonPropertyName("threshold3")]
    public GlobalEventThreshold? Threshold3 { get; init; }

    /// <summary>Gets or sets the fourth point threshold.</summary>
    /// <value>The <c>threshold4</c> object; <see langword="null"/> when the document leaves it out.</value>
    [JsonPropertyName("threshold4")]
    public GlobalEventThreshold? Threshold4 { get; init; }

    /// <summary>Gets or sets the fifth point threshold.</summary>
    /// <value>The <c>threshold5</c> object; <see langword="null"/> when the document leaves it out.</value>
    [JsonPropertyName("threshold5")]
    public GlobalEventThreshold? Threshold5 { get; init; }

    /// <summary>Gets the five thresholds in order; native builds all five, and one the document leaves out has goal 0 and no rewards.</summary>
    /// <value>Five thresholds, the first at index 0.</value>
    [JsonIgnore]
    public ImmutableArray<GlobalEventThreshold> Thresholds =>
    [
        Threshold1 ?? new GlobalEventThreshold(),
        Threshold2 ?? new GlobalEventThreshold(),
        Threshold3 ?? new GlobalEventThreshold(),
        Threshold4 ?? new GlobalEventThreshold(),
        Threshold5 ?? new GlobalEventThreshold(),
    ];
}
