using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.StickerBook;

/// <summary>The sticker collection a live event of type 42 adds to the sticker book.</summary>
public sealed record StickerCollectionEventDefinition
{
    /// <summary>The live event type of a sticker collection.</summary>
    public const int EventType = 42;

    /// <summary>Gets or sets the sticker book collection the event adds.</summary>
    /// <value>The <c>collection</c> name, such as <c>Collection107</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("collection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Collection { get; init; }

    /// <summary>Gets or sets the collection's decorations.</summary>
    /// <value>The <c>decorations</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decorations")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<StickerCollectionDecorationDefinition>? Decorations { get; init; }

    /// <summary>Gets or sets the reward given instead when the player cannot receive the completion reward.</summary>
    /// <value>The <c>fallbackReward</c> item name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("fallbackReward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FallbackReward { get; init; }

    /// <summary>Gets or sets how many of the fallback item the player gets.</summary>
    /// <value>The <c>fallbackRewardAmount</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("fallbackRewardAmount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FallbackRewardAmount { get; init; }

    /// <summary>Gets or sets whether the collection is one of special creatures.</summary>
    /// <value>The <c>isSpecialCreatureCollection</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("isSpecialCreatureCollection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SpecialCreatureCollection { get; init; }

    /// <summary>Gets or sets the rewards given along the way.</summary>
    /// <value>The <c>milestoneRewards</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("milestoneRewards")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<StickerCollectionMilestoneDefinition>? MilestoneRewards { get; init; }

    /// <summary>Gets or sets the completion reward.</summary>
    /// <value>The <c>reward</c> item name, such as <c>FreeDiamonds</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("reward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reward { get; init; }

    /// <summary>Gets or sets the amount of the completion reward.</summary>
    /// <value>The <c>rewardAmount</c>.</value>
    [JsonPropertyName("rewardAmount")]
    public int RewardAmount { get; init; }
}
