using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Offers;

/// <summary>How an offer that is also sold in the Supercell Store appears there.</summary>
public sealed record SupercellStoreEntryDefinition
{
    /// <summary>Gets or sets the store description.</summary>
    /// <value>The <c>Description</c> text key, such as <c>TID_CASH_PACK_2</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Gets or sets whether the offer is marked as exclusive to the store.</summary>
    /// <value>The <c>Exclusive</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Exclusive")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Exclusive { get; init; }

    /// <summary>Gets or sets the store tags.</summary>
    /// <value>The <c>Tags</c>, such as <c>store:category:gem</c>, which pick the store category; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Tags")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<string>? Tags { get; init; }

    /// <summary>Gets or sets the image the store shows for the offer.</summary>
    /// <value>The <c>Image</c> asset; <see langword="null"/> when the store uses the offer's own art.</value>
    [JsonPropertyName("Image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? Image { get; init; }
}
