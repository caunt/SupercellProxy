using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Billing;

/// <summary>The store state the game keeps: creator support and purchases waiting for delivery.</summary>
public sealed record BillingManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the content creator the player supports.</summary>
    /// <value>The creator tag saved as <c>CreatorTag</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("CreatorTag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CreatorTag { get; init; }

    /// <summary>Gets or sets when the creator support ends.</summary>
    /// <value>Seconds saved as <c>CreatorExpiration</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("CreatorExpiration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CreatorExpiration { get; init; }

    /// <summary>Gets or sets the purchases waiting for delivery.</summary>
    /// <value>One entry per purchase, saved as <c>PendingPurchases</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("PendingPurchases")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<PendingPurchaseSnapshot>? PendingPurchases { get; init; }

    /// <summary>Gets or sets the shop items waiting for delivery.</summary>
    /// <value>Shop item data ids saved as <c>pending_shop_datas</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("pending_shop_datas")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? PendingShopItems { get; init; }
}
