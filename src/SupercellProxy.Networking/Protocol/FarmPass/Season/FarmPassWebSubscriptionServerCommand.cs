using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>Reports a Farm Pass subscription bought, refunded or cancelled on the web (native execute 0x1004ecadc).</summary>
/// <param name="Kind">What happened: 0 a purchase, 1 a refund, 2 a cancellation; native drops other values.</param>
/// <param name="PeriodId">The subscription month, as the year and the month (1 to 12) with a separator; native drops a refund or
/// cancellation with an unreadable period.</param>
/// <param name="PurchaseId">The web purchase the report is about; a purchase already recorded for another month is dropped.</param>
/// <param name="OfferReference">The offer the pass was bought from; native reads the offer's live event id after its <c>chronos</c>
/// token.</param>
/// <param name="ProductType">The subscription product of a purchase; native stores a negative value as 5.</param>
public sealed record FarmPassWebSubscriptionServerCommand(int Kind, string? PeriodId, string? PurchaseId, string? OfferReference, int ProductType) : CodecServerCommand<FarmPassWebSubscriptionServerCommand>, ICommandCodecProvider<FarmPassWebSubscriptionServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FarmPassWebSubscriptionServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.Kind,
        Codecs.OptionalUtf8String,
        static command => command.PeriodId,
        Codecs.OptionalUtf8String,
        static command => command.PurchaseId,
        Codecs.OptionalUtf8String,
        static command => command.OfferReference,
        Codecs.VarInt,
        static command => command.ProductType,
        static (kind, periodId, purchaseId, offerReference, productType) => new FarmPassWebSubscriptionServerCommand(kind,
            periodId,
            purchaseId,
            offerReference,
            productType)));
}
