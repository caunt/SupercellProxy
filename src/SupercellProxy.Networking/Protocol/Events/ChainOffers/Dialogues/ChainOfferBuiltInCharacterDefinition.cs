using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;

/// <summary>A character built into the game that speaks a dialogue line.</summary>
public sealed record ChainOfferBuiltInCharacterDefinition
{
    /// <summary>Gets or sets which built-in character speaks.</summary>
    /// <value>The <c>Name</c>, such as <c>Greg</c> or <c>Greg_Cheerup</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }
}
