using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Analytics;

/// <summary>One analytics event of a batch, such as <c>connection_failed</c> or <c>chronos_content_download_failed</c>.</summary>
/// <param name="Name">The event name.</param>
/// <param name="SecondsSinceSessionStart">How long after the session started the event happened, in seconds.</param>
/// <param name="SessionTimeMilliseconds">Wall-clock time of the session when the event happened, in milliseconds.</param>
/// <param name="ActiveTimeMilliseconds">Session time when the event happened without the time the game spent paused, in milliseconds.</param>
/// <param name="Properties">The event properties.</param>
/// <param name="Context">The event context, when present.</param>
public sealed record AnalyticsEvent(string? Name,
    long SecondsSinceSessionStart,
    long SessionTimeMilliseconds,
    long ActiveTimeMilliseconds,
    ReadOnlyMemory<AnalyticsProperty> Properties,
    AnalyticsContext? Context) : ICodecProvider<AnalyticsEvent>
{
    /// <inheritdoc />
    public static ICodec<AnalyticsEvent> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static analyticsEvent => analyticsEvent.Name,
        Codecs.BigEndianInt64,
        static analyticsEvent => analyticsEvent.SecondsSinceSessionStart,
        Codecs.BigEndianInt64,
        static analyticsEvent => analyticsEvent.SessionTimeMilliseconds,
        Codecs.BigEndianInt64,
        static analyticsEvent => analyticsEvent.ActiveTimeMilliseconds,
        AnalyticsProperty.ListCodec,
        static analyticsEvent => analyticsEvent.Properties,
        Codecs.Optional(AnalyticsContext.Codec),
        static analyticsEvent => analyticsEvent.Context,
        static (name, secondsSinceSessionStart, sessionTimeMilliseconds, activeTimeMilliseconds, properties, context) => new AnalyticsEvent(name,
            secondsSinceSessionStart,
            sessionTimeMilliseconds,
            activeTimeMilliseconds,
            properties,
            context));
}
