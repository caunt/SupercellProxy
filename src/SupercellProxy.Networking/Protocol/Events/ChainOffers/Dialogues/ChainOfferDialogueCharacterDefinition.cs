using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;

/// <summary>Who speaks a dialogue line: a type and an object for that type.</summary>
public sealed record ChainOfferDialogueCharacterDefinition
{
    /// <summary>Gets or sets the built-in character that speaks.</summary>
    /// <value>The <c>BuiltIn</c> object; <see langword="null"/> when the speaker is of another type.</value>
    [JsonPropertyName("BuiltIn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferBuiltInCharacterDefinition? BuiltIn { get; init; }

    /// <summary>Gets or sets the speaker type.</summary>
    /// <value>The <c>Type</c> as a decimal string, <c>0</c> for a built-in character; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}
