using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;

/// <summary>A named dialogue a chain offer plays, such as before a chapter or after a claimed step.</summary>
public sealed record ChainOfferDialogueDefinition
{
    /// <summary>Gets or sets the name steps and chapters refer to the dialogue by.</summary>
    /// <value>The <c>Id</c>, such as <c>Day 1 Dialogue sequence</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Gets or sets the lines, in the order they are shown.</summary>
    /// <value>The <c>Lines</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Lines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<ChainOfferDialogueLineDefinition>? Lines { get; init; }
}
