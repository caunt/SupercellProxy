using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Offers;

/// <summary>How the player has met one shop offer.</summary>
public sealed record OfferDataSnapshot
{
    /// <summary>Gets or sets which shop offer this entry tracks.</summary>
    /// <value>The data id of the offer's row in the offers table, saved as <c>LogicOfferDataGlobalID</c>.</value>
    [JsonPropertyName("LogicOfferDataGlobalID")]
    public int OfferGlobalId { get; init; }

    /// <summary>Gets or sets how many times the player has bought the offer.</summary>
    /// <value>The count saved as <c>TimesBought</c>.</value>
    [JsonPropertyName("TimesBought")]
    public int TimesBought { get; init; }

    /// <summary>Gets or sets the offer's state for the player.</summary>
    /// <value>The state saved as <c>OfferState</c>.</value>
    [JsonPropertyName("OfferState")]
    public int OfferState { get; init; }

    /// <summary>Gets or sets how many times the player has been shown the offer.</summary>
    /// <value>The count saved as <c>TimesSeen</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("TimesSeen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TimesSeen { get; init; }
}
