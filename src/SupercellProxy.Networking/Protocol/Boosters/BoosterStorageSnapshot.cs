using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;
using SupercellProxy.Networking.Protocol.Boosters.Storage;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>Represents the decoded <c>BoosterStorage</c> avatar-data document.</summary>
public sealed record BoosterStorageSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the retained booster storage slots.</summary>
    /// <value>The stored boosters saved as <c>BoosterSlotsV3</c>, one entry per booster in saved order; empty by default.</value>
    [JsonPropertyName("BoosterSlotsV3")]
    public ImmutableArray<BoosterSlotSnapshot> BoosterSlots { get; init; } = [];

    /// <summary>Gets or sets the stored boosters in the oldest save form.</summary>
    /// <value>The slots saved as <c>BoosterSlots</c>, which native still reads before <see cref="BoosterSlots"/>; <see langword="null"/> in the current save form.</value>
    [JsonPropertyName("BoosterSlots")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<LegacyBoosterSlotSnapshot>? LegacyBoosterSlots { get; init; }
}
