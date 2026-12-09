using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Shop;

/// <summary>How often one decoration-event shop item was bought (native item record, save 0x1005abd90).</summary>
public sealed record DecorationShopPurchaseItemSnapshot
{
    /// <summary>Gets or sets the item's position in the shop.</summary>
    /// <value>The <c>decoEventPurchaseRecordItemId</c>.</value>
    [JsonPropertyName("decoEventPurchaseRecordItemId")]
    public int ItemIndex { get; init; }

    /// <summary>Gets or sets how often the normal tier was bought.</summary>
    /// <value>The <c>decoEventPurchaseRecordCount</c>.</value>
    [JsonPropertyName("decoEventPurchaseRecordCount")]
    public int Count { get; init; }

    /// <summary>Gets or sets how often the fallback tier was bought.</summary>
    /// <value>The <c>decoEventPurchaseRecordFallbackCount</c>.</value>
    [JsonPropertyName("decoEventPurchaseRecordFallbackCount")]
    public int FallbackCount { get; init; }
}
