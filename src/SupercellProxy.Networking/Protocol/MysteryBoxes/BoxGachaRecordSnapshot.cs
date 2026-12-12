using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.MysteryBoxes;

/// <summary>The rewards one box gacha event has paid the player.</summary>
public sealed record BoxGachaRecordSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the gacha event.</summary>
    /// <value>The event id saved as <c>eventId</c>.</value>
    [JsonPropertyName("eventId")]
    public int EventId { get; init; }

    /// <summary>Gets or sets when the event last paid a reward.</summary>
    /// <value>Seconds saved as <c>lastRewardTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("lastRewardTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LastRewardTime { get; init; }

    /// <summary>Gets or sets the rewards paid.</summary>
    /// <value>Reward data ids saved as <c>rewards</c>, paired by index with <see cref="Amounts"/>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("rewards")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? Rewards { get; init; }

    /// <summary>Gets or sets how many of each reward were paid.</summary>
    /// <value>Amounts saved as <c>amounts</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("amounts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? Amounts { get; init; }
}
