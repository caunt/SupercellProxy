using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>The progress the player has made toward the conditions that unlock boosters.</summary>
public sealed record BoosterConditionsSnapshot
{
    /// <summary>Gets or sets the data rows the conditions count.</summary>
    /// <value>Data ids saved as <c>datas</c>, paired by index with <see cref="Values"/>; empty when nothing is counted.</value>
    [JsonPropertyName("datas")]
    public ImmutableArray<int> DataGlobalIds { get; init; } = [];

    /// <summary>Gets or sets the count reached for each row in <see cref="DataGlobalIds"/>.</summary>
    /// <value>Counts saved as <c>values</c>; empty when nothing is counted.</value>
    [JsonPropertyName("values")]
    public ImmutableArray<int> Values { get; init; } = [];
}
