using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.MysteryBoxes;

/// <summary>The rewards each box gacha event has paid the player.</summary>
public sealed record GachaHistorySnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the record of each box gacha event.</summary>
    /// <value>One record per event, saved as <c>boxGachaRecords</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("boxGachaRecords")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<BoxGachaRecordSnapshot>? BoxGachaRecords { get; init; }
}
