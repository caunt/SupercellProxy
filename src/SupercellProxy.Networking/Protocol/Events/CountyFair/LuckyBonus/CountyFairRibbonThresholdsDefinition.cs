using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair.LuckyBonus;

/// <summary>The ribbon counts at which the County Fair gives a lucky bonus ticket.</summary>
public sealed record CountyFairRibbonThresholdsDefinition
{
    /// <summary>Gets or sets the ribbon counts.</summary>
    /// <value>The <c>RibbonAmounts</c>, such as 100 and 300; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("RibbonAmounts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? RibbonAmounts { get; init; }
}
