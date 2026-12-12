using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Billing;

/// <summary>Sends an Amazon receipt for verification.</summary>
/// <param name="TransactionId">Amazon's identifier of the purchase, which keeps the same purchase from being credited twice.</param>
/// <param name="ProductId">Store product that was bought.</param>
/// <param name="CurrencyCode">Currency the player paid in.</param>
/// <param name="Price">Price the store showed the player, as text.</param>
/// <param name="PurchaseData">Receipt data from Amazon that the server checks with Amazon.</param>
/// <param name="Signature">Signature that comes with the receipt data, if Amazon supplied one.</param>
/// <param name="ShopEventId">Live event id of the shop event that offered the package, or <see langword="null"/> when the message ends before it; the server echoes it as the EventId of the purchase confirmation.</param>
/// <param name="ShopEventVariantId">Variant of that shop event; echoed as the VariantId of the confirmation.</param>
/// <param name="FarmPassPurchase">Farm Pass purchase slot the package is for; -1 when it is not a Farm Pass purchase (the constructor default); echoed as FarmPassPurchase of the confirmation.</param>
public sealed record VerifyAmazonBillingReceiptMessage(string? TransactionId,
    string? ProductId,
    string? CurrencyCode,
    string? Price,
    string? PurchaseData,
    string? Signature,
    int? ShopEventId,
    int? ShopEventVariantId,
    int? FarmPassPurchase) : CodecMessage<VerifyAmazonBillingReceiptMessage>, ICodecProvider<VerifyAmazonBillingReceiptMessage>
{
    /// <inheritdoc />
    public static ICodec<VerifyAmazonBillingReceiptMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.TransactionId,
        Codecs.OptionalUtf8String,
        static message => message.ProductId,
        Codecs.OptionalUtf8String,
        static message => message.CurrencyCode,
        Codecs.OptionalUtf8String,
        static message => message.Price,
        Codecs.OptionalUtf8String,
        static message => message.PurchaseData,
        Codecs.OptionalUtf8String,
        static message => message.Signature,
        Codecs.TrailingValue(Codecs.BigEndianInt32),
        static message => message.ShopEventId,
        Codecs.TrailingValue(Codecs.BigEndianInt32),
        static message => message.ShopEventVariantId,
        Codecs.TrailingValue(Codecs.VarInt),
        static message => message.FarmPassPurchase,
        static (transactionId, productId, currencyCode, price, purchaseData, signature, shopEventId, shopEventVariantId, farmPassPurchase) => new VerifyAmazonBillingReceiptMessage(transactionId,
            productId,
            currencyCode,
            price,
            purchaseData,
            signature,
            shopEventId,
            shopEventVariantId,
            farmPassPurchase));
}
