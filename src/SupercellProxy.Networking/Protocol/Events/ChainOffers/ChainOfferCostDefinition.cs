using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.ChainOffers.Steps;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers;

/// <summary>Identifies a chain step's purchase category.</summary>
public sealed record ChainOfferCostDefinition
{
    /// <summary>Gets or sets the cost kind: the name of the cost object that is filled in, such as Diamonds or IAP.</summary>
    /// <value>The name saved as <c>Type</c>, or <see langword="null"/> when absent.</value>
    [JsonPropertyName("Type")]
    public string? Kind { get; init; }

    /// <summary>Gets or sets the diamond price of a step paid with diamonds.</summary>
    /// <value>The <c>Diamonds</c> object; <see langword="null"/> when the step is paid another way.</value>
    [JsonPropertyName("Diamonds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferDiamondCostDefinition? Diamonds { get; init; }

    /// <summary>Gets or sets the store purchase of a step paid with money.</summary>
    /// <value>The <c>IAP</c> object; <see langword="null"/> when the step is paid another way.</value>
    [JsonPropertyName("IAP")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferPurchaseCostDefinition? Purchase { get; init; }
}
