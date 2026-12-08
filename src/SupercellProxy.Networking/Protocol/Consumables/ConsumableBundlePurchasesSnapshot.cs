using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>The saved consumable bundle purchase counts (native avatar +0x330, <c>ConsumableBundlePurchaseManager</c>).</summary>
public sealed record ConsumableBundlePurchasesSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets how often each bundle was bought.</summary>
    /// <value>One entry per bundle saved under <c>BundlePurchaseCounts</c>; empty when none was bought.</value>
    [JsonPropertyName("BundlePurchaseCounts")]
    public ImmutableArray<BundlePurchaseCountSnapshot> Counts { get; init; } = [];
}
