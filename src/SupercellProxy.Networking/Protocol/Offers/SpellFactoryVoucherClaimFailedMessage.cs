using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Offers;

/// <summary>Reports that claiming a Spell Factory voucher failed.</summary>
/// <param name="Code">Voucher code the player tried to redeem.</param>
/// <param name="Reason">1 already claimed, 2 expired, 3 invalid code, 4 invalidated, 5 conditions not met; anything else is unknown.</param>
/// <param name="Unknown0">A number release 1.74.99 sends after <paramref name="Reason"/>; its meaning is not identified.</param>
/// <param name="UnknownString0">The first of three strings release 1.74.99 sends last; its meaning is not identified.</param>
/// <param name="UnknownString1">The second of those strings.</param>
/// <param name="UnknownString2">The third of those strings.</param>
public sealed record SpellFactoryVoucherClaimFailedMessage(string? Code,
    int Reason,
    int Unknown0 = 0,
    string? UnknownString0 = null,
    string? UnknownString1 = null,
    string? UnknownString2 = null) : CodecMessage<SpellFactoryVoucherClaimFailedMessage>, ICodecProvider<SpellFactoryVoucherClaimFailedMessage>
{
    /// <inheritdoc />
    public static ICodec<SpellFactoryVoucherClaimFailedMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.Code,
        Codecs.VarInt,
        static message => message.Reason,
        Codecs.Since(Release17499.Version, Codecs.VarInt, absent: 0),
        static message => message.Unknown0,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static message => message.UnknownString0,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static message => message.UnknownString1,
        Codecs.Since(Release17499.Version, Codecs.OptionalUtf8String, absent: null),
        static message => message.UnknownString2,
        static (code, reason, unknown0, unknownString0, unknownString1, unknownString2) => new SpellFactoryVoucherClaimFailedMessage(code,
            reason,
            unknown0,
            unknownString0,
            unknownString1,
            unknownString2));
}
