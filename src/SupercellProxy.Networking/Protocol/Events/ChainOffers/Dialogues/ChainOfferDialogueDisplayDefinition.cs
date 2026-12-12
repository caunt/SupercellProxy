using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;

/// <summary>How a dialogue line is shown: a type and an object for that type.</summary>
public sealed record ChainOfferDialogueDisplayDefinition
{
    /// <summary>Gets or sets the empty settings of a line shown in the character pop-up.</summary>
    /// <value>The <c>CharacterPopup</c> object; <see langword="null"/> when the line is shown another way.</value>
    [JsonPropertyName("CharacterPopup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventEmptySettings? CharacterPopup { get; init; }

    /// <summary>Gets or sets the display type.</summary>
    /// <value>The <c>Type</c> as a decimal string, <c>0</c> for the character pop-up; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}
