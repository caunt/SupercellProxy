using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.DeviceLinking;

/// <summary>Delivers a device link code; the client only records the message.</summary>
/// <param name="ErrorCode">Result code sent before the link code, 0 when a code was issued. The client only records the message and never reads it.</param>
/// <param name="Code">Link code to enter on the other device.</param>
/// <param name="ValidSeconds">How many seconds the link code stays valid.</param>
/// <param name="AccountId">Id of the account the link code belongs to.</param>
public sealed record LogicDeviceLinkCodeResponseMessage(int ErrorCode, string? Code, int ValidSeconds, LongId AccountId) : CodecMessage<LogicDeviceLinkCodeResponseMessage>, ICodecProvider<LogicDeviceLinkCodeResponseMessage>
{
    /// <inheritdoc />
    public static ICodec<LogicDeviceLinkCodeResponseMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
        static message => message.ErrorCode,
        Codecs.OptionalUtf8String,
        static message => message.Code,
        Codecs.BigEndianInt32,
        static message => message.ValidSeconds,
        Codecs.LongId,
        static message => message.AccountId,
        static (errorCode, code, validSeconds, accountId) => new LogicDeviceLinkCodeResponseMessage(errorCode,
            code,
            validSeconds,
            accountId));
}
