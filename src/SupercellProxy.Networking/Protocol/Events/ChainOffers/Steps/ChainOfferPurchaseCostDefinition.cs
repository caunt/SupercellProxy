using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Steps;

/// <summary>The store purchase that pays for a chain offer step.</summary>
public sealed record ChainOfferPurchaseCostDefinition
{
    /// <summary>Gets or sets the price tier the purchase is shown at.</summary>
    /// <value>The <c>dynamicPricing</c>, such as <c>0.99 USD</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("dynamicPricing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DynamicPricing { get; init; }

    /// <summary>Gets or sets the store package bought.</summary>
    /// <value>The <c>packageName</c>, such as <c>com.supercell.soil.bundle_099</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("packageName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PackageName { get; init; }
}
