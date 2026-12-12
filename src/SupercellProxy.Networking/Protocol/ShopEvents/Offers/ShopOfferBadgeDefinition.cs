using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Offers;

/// <summary>The discount badge drawn on a shop offer.</summary>
public sealed record ShopOfferBadgeDefinition
{
    /// <summary>Gets or sets the badge text.</summary>
    /// <value>The <c>text</c> shown on the badge, such as <c>POPULAR</c>; <see langword="null"/> when the badge object is empty.</value>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}
