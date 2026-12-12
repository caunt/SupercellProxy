using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Rewards.Purchased;

/// <summary>The copy of a bought Valley shop offer, which native saves wrapped in its own object.</summary>
public sealed record MapGamePurchasedTierRewardSnapshot
{
    /// <summary>Gets or sets the offer as the player bought it.</summary>
    /// <value>The offer saved as <c>tierReward</c> inside the wrapper; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("tierReward")]
    public MapGameShopTierRewardSnapshot? Offer { get; init; }
}
