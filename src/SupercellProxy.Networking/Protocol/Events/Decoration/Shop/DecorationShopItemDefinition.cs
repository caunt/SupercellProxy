using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.ChainOffers;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Shop;

/// <summary>
/// A decoration-event shop item (native item 0x1006020d4, tiers 0x100602298): a normal tier and an optional fallback tier, each with a price in
/// decoration-event currency, a deliverable and a purchase limit.
/// </summary>
public sealed record DecorationShopItemDefinition
{
    /// <summary>Gets or sets the normal tier's price.</summary>
    /// <value>Decoration-event currency, saved as <c>decoCurrencyPrice</c>.</value>
    [JsonPropertyName("decoCurrencyPrice")]
    public int DecorationCurrencyPrice { get; init; }

    /// <summary>Gets or sets the normal tier's reward.</summary>
    /// <value>The <c>deliverable</c>; <see langword="null"/> when the item has none.</value>
    [JsonPropertyName("deliverable")]
    public ChainOfferRewardDefinition? Deliverable { get; init; }

    /// <summary>Gets or sets how many times the normal tier can be bought.</summary>
    /// <value>The <c>limit</c>.</value>
    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    /// <summary>Gets or sets the fallback tier's price.</summary>
    /// <value>Decoration-event currency, saved as <c>fallbackDecoCurrencyPrice</c>.</value>
    [JsonPropertyName("fallbackDecoCurrencyPrice")]
    public int FallbackDecorationCurrencyPrice { get; init; }

    /// <summary>Gets or sets the fallback tier's reward, given when the normal one cannot be received.</summary>
    /// <value>The <c>fallbackDeliverable</c>; <see langword="null"/> when the item has no fallback tier.</value>
    [JsonPropertyName("fallbackDeliverable")]
    public ChainOfferRewardDefinition? FallbackDeliverable { get; init; }

    /// <summary>Gets or sets how many times the fallback tier can be bought.</summary>
    /// <value>The <c>fallbackLimit</c>.</value>
    [JsonPropertyName("fallbackLimit")]
    public int FallbackLimit { get; init; }

    /// <summary>Gets or sets whether the item is hidden, which makes it unbuyable.</summary>
    /// <value><see langword="true"/> if the document sets <c>hide</c>; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("hide")]
    public bool Hide { get; init; }

    /// <summary>Gets or sets whether the item shows the event's remaining time.</summary>
    /// <value>The <c>showTimer</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("showTimer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowTimer { get; init; }

    /// <summary>Gets or sets the item's place in the shop.</summary>
    /// <value>The <c>sortOrder</c> position; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("sortOrder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SortOrder { get; init; }
}
