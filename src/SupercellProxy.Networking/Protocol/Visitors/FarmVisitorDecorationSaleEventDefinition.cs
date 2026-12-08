using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors;

/// <summary>A yard-sale event, during which farm visitors sometimes ask to buy decorations the farm keeps in storage.</summary>
public sealed record FarmVisitorDecorationSaleEventDefinition
{
    /// <summary>The live event type of yard-sale events.</summary>
    public const int EventType = 13;

    /// <summary>Gets or sets the decorations visitors may ask for, each with the amount asked and the price paid.</summary>
    /// <value>
    /// The event document's <c>decoItems</c> list in its listed order; the same decoration can appear more than once with different amounts and
    /// prices. Empty when the document lists none.
    /// </value>
    [JsonPropertyName("decoItems")]
    public ImmutableArray<FarmVisitorDecorationSaleItem> Items { get; init; } = [];

    /// <summary>Gets or sets the percentage chance that a new visitor asks for a decoration instead of an ordinary good.</summary>
    /// <value>A whole percentage from 0 to 100, such as 75; 0 when the document omits <c>probabilityOfRequestingSpecialItems</c>.</value>
    [JsonPropertyName("probabilityOfRequestingSpecialItems")]
    public int ProbabilityOfRequestingSpecialItems { get; init; }
}
