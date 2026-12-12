using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Analytics;

/// <summary>The first optional analytics context part: the battery level at the start and end of the session, and whether the device was charging.</summary>
/// <param name="LevelAtSessionStart">Battery percentage when the session started.</param>
/// <param name="LevelAtSessionEnd">Battery percentage when the session ended.</param>
/// <param name="IsCharging">Whether the device was charging.</param>
public sealed record AnalyticsBatteryLevel(int LevelAtSessionStart, int LevelAtSessionEnd, bool IsCharging) : ICodecProvider<AnalyticsBatteryLevel>
{
    /// <inheritdoc />
    public static ICodec<AnalyticsBatteryLevel> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.LevelAtSessionStart,
        Codecs.VarInt,
        static value => value.LevelAtSessionEnd,
        Codecs.Boolean,
        static value => value.IsCharging,
        static (levelAtSessionStart, levelAtSessionEnd, flag) => new AnalyticsBatteryLevel(levelAtSessionStart,
            levelAtSessionEnd,
            flag));
}
