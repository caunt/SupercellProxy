using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Shop;

/// <summary>One decoration-event shop's purchases (native event record, save 0x1005ab9d8).</summary>
public sealed record DecorationShopPurchaseRecordSnapshot
{
    /// <summary>Gets or sets the shop's live event id.</summary>
    /// <value>The <c>decoEventPurchaseRecordEvent</c>.</value>
    [JsonPropertyName("decoEventPurchaseRecordEvent")]
    public int EventId { get; init; }

    /// <summary>Gets or sets the shop's item records.</summary>
    /// <value>The <c>decoEventPurchaseRecordItems</c> list.</value>
    [JsonPropertyName("decoEventPurchaseRecordItems")]
    public ImmutableArray<DecorationShopPurchaseItemSnapshot> Items { get; init; } = [];
}
