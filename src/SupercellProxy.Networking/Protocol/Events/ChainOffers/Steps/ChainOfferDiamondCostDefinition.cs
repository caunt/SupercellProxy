using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Steps;

/// <summary>The diamond price of a chain offer step.</summary>
public sealed record ChainOfferDiamondCostDefinition
{
    /// <summary>Gets or sets how many diamonds the step costs.</summary>
    /// <value>The <c>amount</c>.</value>
    [JsonPropertyName("amount")]
    public int Amount { get; init; }
}
