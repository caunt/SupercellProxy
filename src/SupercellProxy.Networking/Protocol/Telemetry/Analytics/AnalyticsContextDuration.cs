using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Analytics;

/// <summary>The fifth optional analytics context part: one measured duration, such as the app launch or the farm load.</summary>
/// <param name="Type">Which measurement the duration belongs to; 1 for the app launch and 2 for the farm load in the captures.</param>
/// <param name="DurationMilliseconds">Length of the measurement in milliseconds.</param>
public sealed record AnalyticsContextDuration(int Type, long DurationMilliseconds) : ICodecProvider<AnalyticsContextDuration>
{
    /// <inheritdoc />
    public static ICodec<AnalyticsContextDuration> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
        static value => value.Type,
        Codecs.BigEndianInt64,
        static value => value.DurationMilliseconds,
        static (@value, durationMilliseconds) => new AnalyticsContextDuration(value, durationMilliseconds));
}
