using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.StickerBook;

/// <summary>One decoration of a sticker collection and where the player can get it.</summary>
public sealed record StickerCollectionDecorationDefinition
{
    /// <summary>Gets or sets the title shown instead of the source name.</summary>
    /// <value>The <c>customSourceTitle</c> text; <see langword="null"/> when the source name is shown.</value>
    [JsonPropertyName("customSourceTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CustomSourceTitle { get; init; }

    /// <summary>Gets or sets the decoration whose sticker the player collects.</summary>
    /// <value>The <c>decoration</c> name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decoration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Decoration { get; init; }

    /// <summary>Gets or sets the text shown while the decoration cannot be got yet.</summary>
    /// <value>The <c>notYetAvailableCustomText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("notYetAvailableCustomText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NotYetAvailableText { get; init; }

    /// <summary>Gets or sets where the decoration comes from.</summary>
    /// <value>The <c>source</c>, such as <c>Seasonal Catalogue</c> or <c>Time Limited Offer</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("source")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Source { get; init; }
}
