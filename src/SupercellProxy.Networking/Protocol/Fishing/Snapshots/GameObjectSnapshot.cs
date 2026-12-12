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

    /// <summary>Reads a fish's entry in the fishing hut's fish book, which native saves under the fish's data name.</summary>
    /// <param name="fishName">The fish's name in the fishes table, such as <c>Fish_1</c>.</param>
    /// <returns>The value saved under the fish's name, 1 in every save seen so far; <see langword="null"/> when the hut has no entry for the fish.</returns>
    public int? FishBookEntry(string fishName)
    {
        return TryGetRetainedInt32(fishName, out int entry) ? entry : null;
    }

    /// <summary>Reads a fish's trophy bits in the fishing hut's fish book, which native saves under the fish's data name followed by <c>Trophies</c>.</summary>
    /// <param name="fishName">The fish's name in the fishes table, such as <c>Fish_1</c>.</param>
    /// <returns>
    /// The bits saved as <c>&lt;FishName&gt;Trophies</c>: bits 0 to 3 the medals earned, 8 to 11 the medals seen and 16 and 17 the new tags seen;
    /// <see langword="null"/> when the hut has no entry for the fish.
    /// </returns>
    public int? FishTrophies(string fishName)
    {
        return TryGetRetainedInt32(fishName + "Trophies", out int trophies) ? trophies : null;
    }
}
