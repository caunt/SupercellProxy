using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MapGame.Wallets;
using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.MapGame.Rewards;

/// <summary>Retains the ordinary shop reward groups for one Valley instance.</summary>
public sealed record MapGamePromotionInventorySnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets whether the ordinary offers have been drawn for this game.</summary>
    /// <value><see langword="true"/> if the tier-1 offers have been drawn for this game; otherwise, <see langword="false"/>.</value>
    public bool Initialized { get; init; }

    /// <summary>Gets or sets the owning map instance.</summary>
    /// <value>The id of the Valley game this inventory belongs to; <see langword="null"/> when not saved.</value>
    public MapGameInstanceIdSnapshot? MapInstanceId { get; init; }

    /// <summary>Gets or sets the offers already bought from this game's shop.</summary>
    /// <value>A copy of each bought offer with its day, in purchase order. Empty by default.</value>
    public ImmutableArray<MapGamePurchasedRewardSnapshot> PurchasedRewards { get; init; } = [];

    /// <summary>Gets or sets the reward groups with their promotion boxes.</summary>
    /// <value>Daily groups of ordinary shop choices. Empty by default.</value>
    public ImmutableArray<MapGamePromotionRewardGroupSnapshot> RewardsTier1 { get; init; } = [];

    /// <summary>Gets or sets the exclusive offers kept as table rows.</summary>
    /// <value>Rows of mapgame_shop_rewards.csv; real saves keep the exclusive offers in <see cref="ShopRewardsTier2"/> instead. Empty by default.</value>
    public ImmutableArray<int> RewardsTier2 { get; init; } = [];

    /// <summary>Gets or sets the three exclusive shop offers resolved from the season configuration.</summary>
    /// <value>One offer per exclusive slot, in slot order. Empty by default.</value>
    public ImmutableArray<MapGameShopRewardSnapshot> ShopRewardsTier2 { get; init; } = [];
}
