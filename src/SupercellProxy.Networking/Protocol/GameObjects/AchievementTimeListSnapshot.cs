using System.Collections.Immutable;

using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;


namespace SupercellProxy.Networking.Protocol.GameObjects;

/// <summary>Times of the recent actions counted by one timed achievement (finish a number of actions within some minutes).</summary>
public sealed record AchievementTimeListSnapshot
{
    /// <summary>Gets or sets the global id of the achievement the list counts for.</summary>
    /// <value>The id saved as <c>DataID</c>; <see langword="null"/> in older saves that do not carry it.</value>
    [JsonPropertyName("DataID")]
    public int? AchievementDataId { get; init; }

    /// <summary>Gets or sets the timed achievement action: 5 harvest crops, 6 collect animal goods, 7 deliver truck orders.</summary>
    /// <value>The code saved as <c>Action</c>.</value>
    [JsonPropertyName("Action")]
    public int AchievementAction { get; init; }

    /// <summary>Gets or sets the game-tick times of the counted actions still inside the achievement's time window.</summary>
    /// <value>Each entry, saved under <c>List</c>, as raw JSON so it is written back unchanged; empty by default.</value>
    [JsonPropertyName("List")]
    public ImmutableArray<EncodedDocumentValue> ActionTimes { get; init; } = [];
}
