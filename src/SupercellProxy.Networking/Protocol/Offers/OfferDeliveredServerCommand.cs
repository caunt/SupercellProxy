using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Offers;

/// <summary>Delivers the goods of a purchased offer.</summary>
/// <param name="Goods">Goods the offer grants.</param>
/// <param name="OfferId">Offer that was bought.</param>
/// <param name="RewardMode">Delivery mode number native uses to decide where the goods go.</param>
/// <param name="Count">Purchase count sent with the delivery.</param>
/// <param name="ProductId">Store product the payment went through.</param>
/// <param name="UnknownString0">A string release 1.74.99 sends after <paramref name="ProductId"/>; its meaning is not identified.</param>
/// <param name="UnknownBoolean0">A flag release 1.74.99 sends last; its meaning is not identified.</param>
public sealed record OfferDeliveredServerCommand(ReadOnlyMemory<OfferGood> Goods,
    int OfferId,
    int RewardMode,
    int Count,
    string? ProductId,
    string? UnknownString0 = null,
    bool UnknownBoolean0 = false) : CodecServerCommand<OfferDeliveredServerCommand>, ICommandCodecProvider<OfferDeliveredServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<OfferDeliveredServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Memory(OfferGood.Codec),
        static command => command.Goods,
        Codecs.VarInt,
        static command => command.OfferId,
        Codecs.VarInt,
        static command => command.RewardMode,
        Codecs.VarInt,
        static command => command.Count,
        Codecs.OptionalUtf8String,
        static command => command.ProductId,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static command => command.UnknownString0,
        Codecs.Since(Release17499.Version, Codecs.Boolean, absent: false),
        static command => command.UnknownBoolean0,
        static (goods, offerId, rewardMode, count, productId, unknownString0, unknownBoolean0) => new OfferDeliveredServerCommand(goods,
            offerId,
            rewardMode,
            count,
            productId,
            unknownString0,
            unknownBoolean0)));
}
