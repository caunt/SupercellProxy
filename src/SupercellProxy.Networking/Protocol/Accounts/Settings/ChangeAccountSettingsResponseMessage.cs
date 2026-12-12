using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.Settings;

/// <summary>Answers an account settings change; the client applies the setting value.</summary>
/// <param name="Setting">The setting value; positive values are shifted by five before the client applies them.</param>
/// <param name="AttachedId">Optional id sent with the applied setting; zero when the server sends none. The client never reads it.</param>
public sealed record ChangeAccountSettingsResponseMessage(int Setting, LongId AttachedId) : CodecMessage<ChangeAccountSettingsResponseMessage>, ICodecProvider<ChangeAccountSettingsResponseMessage>
{
    /// <inheritdoc />
    public static ICodec<ChangeAccountSettingsResponseMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.Setting,
        Codecs.LongId,
        static message => message.AttachedId,
        static (setting, attachedId) => new ChangeAccountSettingsResponseMessage(setting, attachedId));
}
