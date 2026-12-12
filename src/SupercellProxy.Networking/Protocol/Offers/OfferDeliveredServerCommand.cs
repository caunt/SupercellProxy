using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Offers;

/// <summary>Delivers the goods of a purchased offer.</summary>
/// <param name="Goods">Goods the offer grants.</param>
/// <param name="OfferId">Offer that was bought.</param>
/// <param name="RewardMode">Delivery mode number native uses to decide where the goods go.</param>
/// <param name="DeliveryReason">Why the goods are granted: the reward reason native passes with each grant and to the delivery screen (194 a spell-factory voucher claim, 295 a delivery without a special screen).</param>
/// <param name="Message">Text shown with the delivery: the voucher popup's text, or a floating text after other deliveries; empty for none.</param>
/// <param name="DeepLink">Game link opened when the player closes the delivery popup (for example a hayday-inbox link); <see langword="null"/> or empty for none. Only the spell-factory voucher delivery shows that popup.</param>
/// <param name="Silent">Whether the delivery is shown without its custom message: when set, the client skips the floating text and the voucher popup and shows only the standard purchase confirmation.</param>
public sealed record OfferDeliveredServerCommand(ReadOnlyMemory<OfferGood> Goods,
    int OfferId,
    int RewardMode,
    int DeliveryReason,
    string? Message,
    string? DeepLink = null,
    bool Silent = false) : CodecServerCommand<OfferDeliveredServerCommand>, ICommandCodecProvider<OfferDeliveredServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<OfferDeliveredServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Memory(OfferGood.Codec),
        static command => command.Goods,
        Codecs.VarInt,
        static command => command.OfferId,
        Codecs.VarInt,
        static command => command.RewardMode,
        Codecs.VarInt,
        static command => command.DeliveryReason,
        Codecs.OptionalUtf8String,
        static command => command.Message,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static command => command.DeepLink,
        Codecs.Since(Release17499.Version, Codecs.Boolean, absent: false),
        static command => command.Silent,
        static (goods, offerId, rewardMode, deliveryReason, message, deepLink, silent) => new OfferDeliveredServerCommand(goods,
            offerId,
            rewardMode,
            deliveryReason,
            message,
            deepLink,
            silent)));
}
