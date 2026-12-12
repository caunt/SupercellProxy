using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets the day the fishing hut last saw a catch.</summary>
    /// <value>A day index, saved as <c>LastFishingDayIndex</c>; <see langword="null"/> for objects other than the fishing hut.</value>
    [JsonPropertyName("LastFishingDayIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LastFishingDayIndex { get; init; }

    /// <summary>Gets or sets how many fish of each rarity the player has caught.</summary>
    /// <value>One count per rarity, saved as <c>RarityCatches</c>; <see langword="null"/> for objects other than the fishing hut.</value>
    [JsonPropertyName("RarityCatches")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? RarityCatches { get; init; }

    /// <summary>Gets or sets the running timers of the catch-in-time challenges.</summary>
    /// <value>The challenge timers, saved as <c>CatchInTimeTimers</c>; <see langword="null"/> for objects other than the fishing hut.</value>
    [JsonPropertyName("CatchInTimeTimers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? CatchInTimeTimers { get; init; }

    /// <summary>Gets or sets the catch-in-time challenges the player has completed.</summary>
    /// <value>The completed challenges, saved as <c>CatchInTimeCompleted</c>; <see langword="null"/> for objects other than the fishing hut.</value>
    [JsonPropertyName("CatchInTimeCompleted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? CatchInTimeCompleted { get; init; }

    /// <summary>Gets or sets the catch-over-a-weight challenges the player has completed.</summary>
    /// <value>The completed challenges, saved as <c>CatchWeightOverCompleted</c>; <see langword="null"/> for objects other than the fishing hut.</value>
    [JsonPropertyName("CatchWeightOverCompleted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? CatchWeightOverCompleted { get; init; }
}
