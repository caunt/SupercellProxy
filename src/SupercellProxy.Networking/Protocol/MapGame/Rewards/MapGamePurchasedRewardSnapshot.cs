using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.MapGame.Rewards.Purchased;

namespace SupercellProxy.Networking.Protocol.MapGame.Rewards;

/// <summary>An offer bought from a Valley game's shop, saved in its <c>PurchasedRewards</c> list.</summary>
public sealed record MapGamePurchasedRewardSnapshot
{
    /// <summary>Gets or sets the day the bought offer belongs to.</summary>
    /// <value>The copy's unlock day: the shop day for an ordinary offer, -1 for an exclusive one.</value>
    public int Day { get; init; }

    /// <summary>Gets or sets the bought offer's row.</summary>
    /// <value>The global id of its mapgame_shop_rewards.csv row, saved as <c>RewardGID</c>; 0 when the offer has none.</value>
    [JsonPropertyName("RewardGID")]
    public int RewardGlobalId { get; init; }

    /// <summary>Gets or sets a copy of the bought offer.</summary>
    /// <value>The wrapper saved as <c>TierReward</c> that holds the offer as the player bought it; <see langword="null"/> when not saved.</value>
    public MapGamePurchasedTierRewardSnapshot? TierReward { get; init; }
}
