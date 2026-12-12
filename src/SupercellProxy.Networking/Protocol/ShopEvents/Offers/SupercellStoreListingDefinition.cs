using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Offers;

/// <summary>
/// Whether an offer is also listed in the Supercell Store: a type name, <c>Enabled</c> or <c>Disabled</c>, and an object under that name.
/// </summary>
public sealed record SupercellStoreListingDefinition
{
    /// <summary>Gets or sets the listing type.</summary>
    /// <value>The <c>Type</c>, <c>Enabled</c> or <c>Disabled</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }

    /// <summary>Gets or sets how the offer appears in the store when it is listed.</summary>
    /// <value>The <c>Enabled</c> object; <see langword="null"/> when the listing is disabled.</value>
    [JsonPropertyName("Enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SupercellStoreEntryDefinition? Enabled { get; init; }

    /// <summary>Gets or sets the empty object of a disabled listing.</summary>
    /// <value>The <c>Disabled</c> object; <see langword="null"/> when the listing is enabled.</value>
    [JsonPropertyName("Disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventEmptySettings? Disabled { get; init; }
}
