using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Soil;

/// <summary>Reports that a Soil SDK information screen was closed.</summary>
/// <param name="Timezone">Time zone name of the device, such as Europe/Kiev.</param>
/// <param name="DeviceId">The device's 16-digit hexadecimal identifier.</param>
/// <param name="Platform">Platform of the game: 0 on iOS, 1 on Android.</param>
/// <param name="PushTokenStatus">1 when the device has a push notification token, otherwise 0.</param>
/// <param name="ContentId">The Soil content the event is about.</param>
/// <param name="TimestampMilliseconds">Unix time in milliseconds when the event happened.</param>
/// <param name="NotificationSource">Where the notification came from: 0 none, 1 a live event, 2 the server, 3 the device itself, 4 a friend.</param>
/// <param name="DeepLinkAddress">The link the game was last opened with; empty when none.</param>
/// <param name="ChronosNotificationId">Id of the Chronos push notification; −1 when the notification is not from Chronos.</param>
/// <param name="Properties">Named details of the event.</param>
/// <param name="InteractionKind">Fifth number of the event; not seen in the captures, and its meaning is not identified.</param>
public sealed record SoilInformationClosedAnalyticsMessage(string? Timezone,
    string? DeviceId,
    int Platform,
    int PushTokenStatus,
    string? ContentId,
    long TimestampMilliseconds,
    int NotificationSource,
    string? DeepLinkAddress,
    int ChronosNotificationId,
    ReadOnlyMemory<SoilProperty> Properties,
    int InteractionKind) : CodecMessage<SoilInformationClosedAnalyticsMessage>, ICodecProvider<SoilInformationClosedAnalyticsMessage>
{
    /// <inheritdoc />
    public static ICodec<SoilInformationClosedAnalyticsMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.Timezone,
        Codecs.OptionalUtf8String,
        static message => message.DeviceId,
        Codecs.VarInt,
        static message => message.Platform,
        Codecs.VarInt,
        static message => message.PushTokenStatus,
        Codecs.OptionalUtf8String,
        static message => message.ContentId,
        Codecs.VarLong,
        static message => message.TimestampMilliseconds,
        Codecs.VarInt,
        static message => message.NotificationSource,
        Codecs.OptionalUtf8String,
        static message => message.DeepLinkAddress,
        Codecs.VarInt,
        static message => message.ChronosNotificationId,
        Codecs.Memory(SoilProperty.Codec),
        static message => message.Properties,
        Codecs.VarInt,
        static message => message.InteractionKind,
        static (timezone,
            deviceId,
            platform,
            pushTokenStatus,
            contentId,
            timestampMilliseconds,
            notificationSource,
            text,
            chronosNotificationId,
            properties,
            interactionKind) => new SoilInformationClosedAnalyticsMessage(timezone,
                deviceId,
                platform,
                pushTokenStatus,
                contentId,
                timestampMilliseconds,
                notificationSource,
                text,
                chronosNotificationId,
                properties,
                interactionKind));
}
