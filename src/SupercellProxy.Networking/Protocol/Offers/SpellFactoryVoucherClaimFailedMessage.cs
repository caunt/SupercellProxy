using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Offers;

/// <summary>Reports that claiming a Spell Factory voucher failed.</summary>
/// <param name="Code">Voucher code the player tried to redeem.</param>
/// <param name="Reason">1 already claimed, 2 expired, 3 invalid code, 4 invalidated, 5 conditions not met; release 1.74.99 also sends 6 for a successful claim, for which the client shows no popup.</param>
/// <param name="Source">Where the claim came from, added in release 1.74.99: 1 for the in-game web view, which then gets the result as a script event instead of a popup; 0 otherwise.</param>
/// <param name="ResultMessage">Text the client passes to the web view as the result's message, added in release 1.74.99.</param>
/// <param name="ItemsJson">A JSON array of the granted items, added in release 1.74.99; the client parses it only for a successful claim (reason 6).</param>
/// <param name="WebViewResponseJson">A JSON object the client passes through to the web view as its response when it is not empty, added in release 1.74.99.</param>
public sealed record SpellFactoryVoucherClaimFailedMessage(string? Code,
    int Reason,
    int Source = 0,
    string? ResultMessage = null,
    string? ItemsJson = null,
    string? WebViewResponseJson = null) : CodecMessage<SpellFactoryVoucherClaimFailedMessage>, ICodecProvider<SpellFactoryVoucherClaimFailedMessage>
{
    /// <inheritdoc />
    public static ICodec<SpellFactoryVoucherClaimFailedMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.Code,
        Codecs.VarInt,
        static message => message.Reason,
        Codecs.Since(Release17499.Version, Codecs.VarInt, absent: 0),
        static message => message.Source,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static message => message.ResultMessage,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static message => message.ItemsJson,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static message => message.WebViewResponseJson,
        static (code, reason, source, resultMessage, itemsJson, webViewResponseJson) => new SpellFactoryVoucherClaimFailedMessage(code,
            reason,
            source,
            resultMessage,
            itemsJson,
            webViewResponseJson));
}
