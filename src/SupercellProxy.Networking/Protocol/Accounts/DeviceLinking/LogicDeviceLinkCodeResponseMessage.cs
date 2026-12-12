using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.DeviceLinking;

/// <summary>Delivers a device link code; the client only records the message.</summary>
/// <param name="Value0">Number sent before the code; not identified, since the client never reads the message's fields.</param>
/// <param name="Code">Link code to enter on the other device.</param>
/// <param name="ValidSeconds">How many seconds the link code stays valid.</param>
/// <param name="AccountId">Id of the account the link code belongs to.</param>
public sealed record LogicDeviceLinkCodeResponseMessage(int Value0, string? Code, int ValidSeconds, LongId AccountId) : CodecMessage<LogicDeviceLinkCodeResponseMessage>, ICodecProvider<LogicDeviceLinkCodeResponseMessage>
{
    /// <inheritdoc />
    public static ICodec<LogicDeviceLinkCodeResponseMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
        static message => message.Value0,
        Codecs.OptionalUtf8String,
        static message => message.Code,
        Codecs.BigEndianInt32,
        static message => message.ValidSeconds,
        Codecs.LongId,
        static message => message.AccountId,
        static (value0, code, validSeconds, accountId) => new LogicDeviceLinkCodeResponseMessage(value0,
            code,
            validSeconds,
            accountId));
}
