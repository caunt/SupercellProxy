using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Rewards;

/// <summary>Buys an offer from a Valley game's shop with that game's wallet (execute 0x1004d0214).</summary>
/// <param name="MapGameId">Id of the Valley game whose shop and wallet are used.</param>
/// <param name="RewardIndex">The shop day of an ordinary offer (the key of its tier-1 group); -1 for an exclusive offer.</param>
/// <param name="Reward">The offer as the client shows it, matched against the shop's offers; <see langword="null"/> when not sent.</param>
/// <param name="Promotion">Promotion box sent with the purchase; <see langword="null"/> when there is none.</param>
public sealed record BuyMapGameShopRewardCommand(LongId MapGameId, int RewardIndex, MapGameShopPurchase? Reward, MapGameShopPromotion? Promotion) : CodecCommand<BuyMapGameShopRewardCommand>, ICommandCodecProvider<BuyMapGameShopRewardCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyMapGameShopRewardCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.LongId,
            static command => command.MapGameId,
            Codecs.VarInt,
            static command => command.RewardIndex,
            Codecs.Optional(MapGameShopPurchase.Codec),
            static command => command.Reward,
            Codecs.Optional(MapGameShopPromotion.Codec),
            static command => command.Promotion,
            static (mapGameId, rewardIndex, reward, promotion) => new BuyMapGameShopRewardCommand(mapGameId,
                rewardIndex,
                reward,
                promotion)),
        CommandLayout.MetadataFirst);
}
