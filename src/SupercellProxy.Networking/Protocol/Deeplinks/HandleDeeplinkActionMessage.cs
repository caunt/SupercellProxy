using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Deeplinks;

/// <summary>Sends a deeplink action the client could not handle locally.</summary>
/// <param name="Action">The deeplink's action text, passed on for the server to carry out.</param>
/// <param name="Source">Where the action came from, added in release 1.74.99: 1 for the in-game web view's script bridge, 0 for the native deeplink handler and every other source.</param>
public sealed record HandleDeeplinkActionMessage(string? Action, int Source = 0) : CodecMessage<HandleDeeplinkActionMessage>, ICodecProvider<HandleDeeplinkActionMessage>
{
    /// <inheritdoc />
    public static ICodec<HandleDeeplinkActionMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.Action,
        Codecs.Since(Release17499.Version, Codecs.VarInt, absent: 0),
        static message => message.Source,
        static (action, source) => new HandleDeeplinkActionMessage(action, source));
}
