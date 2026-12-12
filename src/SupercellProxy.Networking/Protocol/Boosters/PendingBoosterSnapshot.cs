using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>Identifies one pending booster.</summary>
public sealed record PendingBoosterSnapshot
{
    /// <summary>Gets or sets the booster's data id.</summary>
    /// <value>The global id of the received booster's row in the boosters table, saved as <c>id</c>.</value>
    [JsonPropertyName("id")]
    public int BoosterDataGlobalId { get; init; }

    /// <summary>Gets or sets the booster in the older save form.</summary>
    /// <value>The data id saved as <c>LogicBoosterDataGlobalID</c>, which native still reads in place of <see cref="BoosterDataGlobalId"/>; <see langword="null"/> in the current save form.</value>
    [JsonPropertyName("LogicBoosterDataGlobalID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LegacyBoosterDataGlobalId { get; init; }
}
