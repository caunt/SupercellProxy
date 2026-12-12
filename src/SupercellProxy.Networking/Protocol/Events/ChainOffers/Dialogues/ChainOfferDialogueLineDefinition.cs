using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;

/// <summary>One line of a chain offer dialogue.</summary>
public sealed record ChainOfferDialogueLineDefinition
{
    /// <summary>Gets or sets who speaks the line.</summary>
    /// <value>The <c>Character</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Character")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferDialogueCharacterDefinition? Character { get; init; }

    /// <summary>Gets or sets how the line is shown.</summary>
    /// <value>The <c>Display</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Display")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferDialogueDisplayDefinition? Display { get; init; }

    /// <summary>Gets or sets what the character says.</summary>
    /// <value>The <c>Text</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}
