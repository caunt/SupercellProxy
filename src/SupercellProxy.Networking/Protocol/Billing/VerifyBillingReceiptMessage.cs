using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Billing;

/// <summary>Sends an App Store receipt for verification.</summary>
/// <param name="PriceLocale">Locale the App Store priced the product in, which gives its currency.</param>
/// <param name="LocalPrice">Price the App Store showed the player, as text.</param>
/// <param name="TransactionId">App Store identifier of the purchase, which keeps the same purchase from being credited twice.</param>
/// <param name="ProductId">Store product that was bought.</param>
/// <param name="Receipt">App Store receipt bytes the server checks with Apple.</param>
/// <param name="ShopEventId">Live event id of the shop event that offered the package, or <see langword="null"/> when the message ends before it; the server echoes it as the EventId of the purchase confirmation.</param>
/// <param name="ShopEventVariantId">Variant of that shop event; echoed as the VariantId of the confirmation.</param>
/// <param name="FarmPassPurchase">Farm Pass purchase slot the package is for; -1 when it is not a Farm Pass purchase; echoed as FarmPassPurchase of the confirmation.</param>
public sealed record VerifyBillingReceiptMessage(string? PriceLocale,
    string? LocalPrice,
    string? TransactionId,
    string? ProductId,
    ReadOnlyMemory<byte>? Receipt,
    int? ShopEventId,
    int? ShopEventVariantId,
    int? FarmPassPurchase) : CodecMessage<VerifyBillingReceiptMessage>, ICodecProvider<VerifyBillingReceiptMessage>
{
    /// <inheritdoc />
    public static ICodec<VerifyBillingReceiptMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.PriceLocale,
        Codecs.OptionalUtf8String,
        static message => message.LocalPrice,
        Codecs.OptionalUtf8String,
        static message => message.TransactionId,
        Codecs.OptionalUtf8String,
        static message => message.ProductId,
        Codecs.OptionalByteArray,
        static message => message.Receipt,
        Codecs.TrailingValue(Codecs.BigEndianInt32),
        static message => message.ShopEventId,
        Codecs.TrailingValue(Codecs.BigEndianInt32),
        static message => message.ShopEventVariantId,
        Codecs.TrailingValue(Codecs.VarInt),
        static message => message.FarmPassPurchase,
        static (priceLocale, localPrice, transactionId, productId, receipt, shopEventId, shopEventVariantId, farmPassPurchase) => new VerifyBillingReceiptMessage(priceLocale,
            localPrice,
            transactionId,
            productId,
            receipt,
            shopEventId,
            shopEventVariantId,
            farmPassPurchase));
}
