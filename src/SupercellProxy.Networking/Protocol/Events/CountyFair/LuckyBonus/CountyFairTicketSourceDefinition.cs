using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair.LuckyBonus;

/// <summary>Where lucky bonus tickets come from: a type name and an object under that name.</summary>
public sealed record CountyFairTicketSourceDefinition
{
    /// <summary>Gets or sets the ribbon counts that give a ticket.</summary>
    /// <value>The <c>SourceRibbonsThreshold</c> object; <see langword="null"/> when the source is of another type.</value>
    [JsonPropertyName("SourceRibbonsThreshold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CountyFairRibbonThresholdsDefinition? RibbonThresholds { get; init; }

    /// <summary>Gets or sets the source type.</summary>
    /// <value>The <c>Type</c>, such as <c>SourceRibbonsThreshold</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}
