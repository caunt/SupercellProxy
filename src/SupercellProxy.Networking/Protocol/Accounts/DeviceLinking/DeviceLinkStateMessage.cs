using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.DeviceLinking;

/// <summary>Carries a device link value and flag.</summary>
/// <param name="ErrorCode">Result code the server sends with this device-link notice. The client never reads it, and no capture contains the message.</param>
/// <param name="IsLinkActive">Flag that follows the result code. The client never reads it, and no capture contains the message.</param>
public sealed record DeviceLinkStateMessage(int ErrorCode, bool IsLinkActive) : CodecMessage<DeviceLinkStateMessage>, ICodecProvider<DeviceLinkStateMessage>
{
    /// <inheritdoc />
    public static ICodec<DeviceLinkStateMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
        static message => message.ErrorCode,
        Codecs.Boolean,
        static message => message.IsLinkActive,
        static (@value, flag) => new DeviceLinkStateMessage(value, flag));
}
