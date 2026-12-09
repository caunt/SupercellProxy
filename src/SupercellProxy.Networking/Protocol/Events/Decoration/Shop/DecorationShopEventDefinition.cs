using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Shop;

/// <summary>The live event document of a decoration-event shop (live event type 45; native parser 0x1006020d4).</summary>
public sealed record DecorationShopEventDefinition
{
    /// <summary>Gets or sets the shop's items.</summary>
    /// <value>The <c>shopItems</c> list, which purchases index.</value>
    [JsonPropertyName("shopItems")]
    public ImmutableArray<DecorationShopItemDefinition> ShopItems { get; init; } = [];
}
