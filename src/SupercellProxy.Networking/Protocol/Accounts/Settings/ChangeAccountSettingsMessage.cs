using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.Settings;

/// <summary>Changes an account languageCode.</summary>
/// <param name="LanguageCode">The client's two-letter language code (for example "EN" or "RU").</param>
/// <param name="NotificationSetupFlags">Bit flags describing the device's notification setup; the client logs "Negative info flag" when the value is negative.</param>
/// <param name="IsSandboxPushToken">Flag sent after the info flags. The iOS client never sets it (always <see langword="false"/>), and every capture has <see langword="false"/>.</param>
/// <param name="PushNotificationToken">The device's push-notification token bytes; empty when the device has none.</param>
public sealed record ChangeAccountSettingsMessage(string? LanguageCode, int NotificationSetupFlags, bool? IsSandboxPushToken, ReadOnlyMemory<byte>? PushNotificationToken)
    : CodecMessage<ChangeAccountSettingsMessage>, ICodecProvider<ChangeAccountSettingsMessage>
{
    /// <inheritdoc />
    public static ICodec<ChangeAccountSettingsMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.LanguageCode,
        Codecs.BigEndianInt32,
        static message => message.NotificationSetupFlags,
        Codecs.TrailingValue(Codecs.Boolean),
        static message => message.IsSandboxPushToken,
        Codecs.Trailing(Codecs.OptionalByteArray, absent: null, static data => data is not null),
        static message => message.PushNotificationToken,
        static (languageCode, value, flag, data) => new ChangeAccountSettingsMessage(languageCode, value, flag, data));
}
