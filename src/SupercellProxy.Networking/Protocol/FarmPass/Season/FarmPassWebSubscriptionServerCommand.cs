using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>Reports a Farm Pass subscription bought, refunded or cancelled on the web (native execute 0x1004ecadc).</summary>
/// <param name="Kind">What happened: 0 a purchase, 1 a refund, 2 a cancellation; native drops other values.</param>
/// <param name="ProductId">App store product the pass was bought as.</param>
/// <param name="TransactionId">App store transaction of the purchase.</param>
/// <param name="Receipt">App store receipt of the purchase.</param>
/// <param name="ProductType">The subscription product of a purchase; native stores a negative value as 5.</param>
public sealed record FarmPassWebSubscriptionServerCommand(int Kind, string? ProductId, string? TransactionId, string? Receipt, int ProductType) : CodecServerCommand<FarmPassWebSubscriptionServerCommand>, ICommandCodecProvider<FarmPassWebSubscriptionServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FarmPassWebSubscriptionServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.Kind,
        Codecs.OptionalUtf8String,
        static command => command.ProductId,
        Codecs.OptionalUtf8String,
        static command => command.TransactionId,
        Codecs.OptionalUtf8String,
        static command => command.Receipt,
        Codecs.VarInt,
        static command => command.ProductType,
        static (kind, productId, transactionId, receipt, productType) => new FarmPassWebSubscriptionServerCommand(kind,
            productId,
            transactionId,
            receipt,
            productType)));
}
