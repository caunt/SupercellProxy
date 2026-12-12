using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Analytics;

/// <summary>Reports a batch of client analytics: session properties such as <c>session_name</c>, an optional context and up to 32 events.</summary>
/// <param name="SessionStartTime">Unix time in seconds when the play session started.</param>
/// <param name="SessionDurationMilliseconds">How long the session lasted, in milliseconds of wall-clock time.</param>
/// <param name="ActiveDurationMilliseconds">How long the session lasted in milliseconds, without the time the game spent paused.</param>
/// <param name="Properties">Named details of the batch, such as <c>session_name</c> with launch or Farm_load.</param>
/// <param name="Context">Device health measured over the session: battery, thermal state, memory and frame statistics, and load times.</param>
/// <param name="Events">Analytics events recorded during the session, at most 32.</param>
public sealed record AnalyticsBatchMessage(long SessionStartTime,
    long SessionDurationMilliseconds,
    long ActiveDurationMilliseconds,
    ReadOnlyMemory<AnalyticsProperty> Properties,
    AnalyticsContext? Context,
    ReadOnlyMemory<AnalyticsEvent> Events) : CodecMessage<AnalyticsBatchMessage>, ICodecProvider<AnalyticsBatchMessage>
{
    /// <inheritdoc />
    public static ICodec<AnalyticsBatchMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt64,
        static message => message.SessionStartTime,
        Codecs.BigEndianInt64,
        static message => message.SessionDurationMilliseconds,
        Codecs.BigEndianInt64,
        static message => message.ActiveDurationMilliseconds,
        AnalyticsProperty.ListCodec,
        static message => message.Properties,
        Codecs.Optional(AnalyticsContext.Codec),
        static message => message.Context,
        Codecs.Memory(AnalyticsEvent.Codec),
        static message => message.Events,
        static (sessionStartTime, sessionDurationMilliseconds, activeDurationMilliseconds, properties, context, events) => new AnalyticsBatchMessage(sessionStartTime,
            sessionDurationMilliseconds,
            activeDurationMilliseconds,
            properties,
            context,
            events));
}
