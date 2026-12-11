using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.RoadsideShops.AiShop;

/// <summary>A stand of Greg's roadside shop: the goods it offers, how many and for how much.</summary>
public sealed record AiRoadsideStandSnapshot
{
    /// <summary>Gets or sets the goods on the stand.</summary>
    /// <value>The global id of the offered item, saved as <c>Data</c>.</value>
    [JsonPropertyName("Data")]
    public int ItemGlobalId { get; init; }

    /// <summary>Gets or sets the coins asked for the whole stand.</summary>
    /// <value>The price of all the stand's goods together, saved as <c>Price</c>.</value>
    public int Price { get; init; }

    /// <summary>Gets or sets how many of the item the stand holds.</summary>
    /// <value>The number of goods on the stand, saved as <c>Count</c>.</value>
    public int Count { get; init; }

    /// <summary>Gets or sets whether the stand is advertised.</summary>
    /// <value><see langword="true"/> if the stand carries an advertisement, saved as <c>Advertised</c>; otherwise, <see langword="false"/>.</value>
    public bool Advertised { get; init; }

    /// <summary>Gets or sets the high word of the account id some stands keep.</summary>
    /// <value>The value saved as <c>BH</c>, or <see langword="null"/> when the stand has none.</value>
    [JsonPropertyName("BH")]
    public int? AccountIdHigh { get; init; }

    /// <summary>Gets or sets the low word of the account id some stands keep.</summary>
    /// <value>The value saved as <c>BL</c>, or <see langword="null"/> when the stand has none.</value>
    [JsonPropertyName("BL")]
    public int? AccountIdLow { get; init; }
}
