using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.StickerBook;

/// <summary>A reward a sticker collection gives once enough of its stickers are collected.</summary>
public sealed record StickerCollectionMilestoneDefinition
{
    /// <summary>Gets or sets the reward given instead when the player cannot receive the reward.</summary>
    /// <value>The <c>fallbackReward</c> item name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("fallbackReward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FallbackReward { get; init; }

    /// <summary>Gets or sets how many of the fallback item the player gets.</summary>
    /// <value>The <c>fallbackRewardAmount</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("fallbackRewardAmount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FallbackRewardAmount { get; init; }

    /// <summary>Gets or sets whether the reward is hidden until it is reached.</summary>
    /// <value>The <c>hidden</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("hidden")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hidden { get; init; }

    /// <summary>Gets or sets the item the player gets when the sticker count is reached.</summary>
    /// <value>The <c>reward</c> item name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("reward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reward { get; init; }

    /// <summary>Gets or sets how many of the item the player gets.</summary>
    /// <value>The <c>rewardAmount</c>.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }

    /// <summary>Gets or sets how many stickers the reward needs.</summary>
    /// <value>The <c>stickersRequired</c>.</value>
    [JsonPropertyName("stickersRequired")]
    public int StickersRequired { get; init; }
}
