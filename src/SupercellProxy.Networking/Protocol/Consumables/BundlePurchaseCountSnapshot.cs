using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>How often one consumable bundle was bought, in <see cref="ConsumableBundlePurchasesSnapshot"/>.</summary>
public sealed record BundlePurchaseCountSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets which bundle these counts limit; a bundle's purchase limit compares its count with NumTimesPurchasable.</summary>
    /// <value>The consumable_bundles.csv data id saved as <c>GlobalID</c>.</value>
    [JsonPropertyName("GlobalID")]
    public int BundleGlobalId { get; init; }

    /// <summary>Gets or sets how often the bundle was bought in total.</summary>
    /// <value>The count saved as <c>LifetimeCount</c>.</value>
    [JsonPropertyName("LifetimeCount")]
    public int LifetimeCount { get; init; }

    /// <summary>Gets or sets the day of the daily count.</summary>
    /// <value>The day index (UTC days since 1970) saved as <c>DailyDay</c>.</value>
    [JsonPropertyName("DailyDay")]
    public int DailyDay { get; init; }

    /// <summary>Gets or sets how often the bundle was bought on <see cref="DailyDay"/>.</summary>
    /// <value>The count saved as <c>DailyCount</c>.</value>
    [JsonPropertyName("DailyCount")]
    public int DailyCount { get; init; }
}
