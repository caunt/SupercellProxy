using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters.Storage;

/// <summary>One stored booster in the oldest save form of the booster storage, which native still reads before the current form.</summary>
public sealed record LegacyBoosterSlotSnapshot
{
    /// <summary>Gets or sets which booster sits in the slot.</summary>
    /// <value>The data id of the booster's row in the boosters table, saved as <c>LogicBoosterDataGlobalID</c>.</value>
    [JsonPropertyName("LogicBoosterDataGlobalID")]
    public int BoosterGlobalId { get; init; }

    /// <summary>Gets or sets a value indicating whether the slot is one of the free storage slots.</summary>
    /// <value><see langword="true"/> if the slot is free storage, saved as <c>FreeStorage</c> only when set; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("FreeStorage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool FreeStorage { get; init; }
}
