using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Rewards;

/// <summary>A Valley shop offer as the client sends it to buy it (decode 0x1005ecbcc), the wire form of a saved offer.</summary>
/// <param name="ShopRewardGlobalId">The offer's row in mapgame_shop_rewards.csv; 0 for an offer without a row.</param>
/// <param name="Tier">The offer's tier: 1 for an ordinary daily offer, 2 for an exclusive one.</param>
/// <param name="UnlockDay">The shop day of an ordinary offer; -1 for an exclusive one.</param>
/// <param name="Rewards">The goods the offer gives; native reads the row's Reward/Amount columns instead when the row is set.</param>
/// <param name="Prices">The Valley coins the offer costs; native reads the row's Coin/Price columns instead when the row is set.</param>
/// <param name="Title">The offer's title text id; <see langword="null"/> when none.</param>
public sealed record MapGameShopPurchase(int ShopRewardGlobalId,
    int Tier,
    int UnlockDay,
    ReadOnlyMemory<MapGameShopGood> Rewards,
    ReadOnlyMemory<MapGameShopGood> Prices,
    string? Title) : ICodecProvider<MapGameShopPurchase>
{
    /// <inheritdoc />
    public static ICodec<MapGameShopPurchase> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.ShopRewardGlobalId,
        Codecs.VarInt,
        static value => value.Tier,
        Codecs.VarInt,
        static value => value.UnlockDay,
        Codecs.Memory(MapGameShopGood.Codec),
        static value => value.Rewards,
        Codecs.Memory(MapGameShopGood.Codec),
        static value => value.Prices,
        Codecs.OptionalUtf8String,
        static value => value.Title,
        static (shopRewardGlobalId, tier, unlockDay, rewards, prices, title) => new MapGameShopPurchase(shopRewardGlobalId,
            tier,
            unlockDay,
            rewards,
            prices,
            title));
}
