using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.GlobalGoals;

/// <summary>The texts and icon a global event shows when the community goal succeeds or fails.</summary>
public sealed record GlobalEventInterfaceDefinition
{
    /// <summary>Gets or sets the extra text shown when the goal fails.</summary>
    /// <value>The <c>failFluff</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("failFluff")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FailFluff { get; init; }

    /// <summary>Gets or sets the text shown when the goal fails.</summary>
    /// <value>The <c>failText</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("failText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FailText { get; init; }

    /// <summary>Gets or sets the title shown when the goal fails.</summary>
    /// <value>The <c>failTitle</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("failTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FailTitle { get; init; }

    /// <summary>Gets or sets the event's icon.</summary>
    /// <value>The <c>iconWebImage</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("iconWebImage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? Icon { get; init; }

    /// <summary>Gets or sets the text shown with the reward.</summary>
    /// <value>The <c>rewardText</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardText { get; init; }

    /// <summary>Gets or sets the title shown with the reward.</summary>
    /// <value>The <c>rewardTitle</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("rewardTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RewardTitle { get; init; }

    /// <summary>Gets or sets the extra text shown when the goal succeeds.</summary>
    /// <value>The <c>successFluff</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("successFluff")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SuccessFluff { get; init; }

    /// <summary>Gets or sets the text shown when the goal succeeds.</summary>
    /// <value>The <c>successText</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("successText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SuccessText { get; init; }

    /// <summary>Gets or sets the title shown when the goal succeeds.</summary>
    /// <value>The <c>successTitle</c> text key; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("successTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SuccessTitle { get; init; }
}
