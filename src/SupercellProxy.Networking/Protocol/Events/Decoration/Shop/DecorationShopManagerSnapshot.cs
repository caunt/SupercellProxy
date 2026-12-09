using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Shop;

/// <summary>The decoration-event shops' purchase records (native DecoEventShopMgr, save 0x1005ac2a8).</summary>
public sealed record DecorationShopManagerSnapshot
{
    /// <summary>Gets or sets the purchases per shop event.</summary>
    /// <value>The <c>decoEventPurchaseRecord</c> list; native omits it while nothing was bought.</value>
    [JsonPropertyName("decoEventPurchaseRecord")]
    public ImmutableArray<DecorationShopPurchaseRecordSnapshot> Records { get; init; } = [];
}
