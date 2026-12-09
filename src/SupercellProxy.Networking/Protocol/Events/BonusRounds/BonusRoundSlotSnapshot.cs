using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.BonusRounds;

/// <summary>One card of a bonus round (native slot, save 0x1004fe4a0).</summary>
public sealed record BonusRoundSlotSnapshot
{
    /// <summary>Gets or sets the round the card belongs to.</summary>
    /// <value>The 0-based <c>Round</c>.</value>
    [JsonPropertyName("Round")]
    public int Round { get; init; }

    /// <summary>Gets or sets the card position the card was revealed at.</summary>
    /// <value>The <c>SlotIndex</c>; -1 while the card is covered.</value>
    [JsonPropertyName("SlotIndex")]
    public int SlotIndex { get; init; } = -1;

    /// <summary>Gets or sets the card's reward.</summary>
    /// <value>The <c>RewardGlobalId</c> object; an id of 0 is a bomb.</value>
    [JsonPropertyName("RewardGlobalId")]
    public BonusRoundRewardSnapshot? Reward { get; init; }
}
