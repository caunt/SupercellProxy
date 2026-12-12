using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Analytics;

/// <summary>The fourth optional analytics context part: the device's thermal state over the session.</summary>
/// <param name="MinimumThermalState">Lowest thermal state the device reached during the session.</param>
/// <param name="MaximumThermalState">Highest thermal state the device reached during the session.</param>
/// <param name="ThermalStateAtSessionStart">Thermal state when the session started.</param>
/// <param name="ThermalStateAtSessionEnd">Thermal state when the session ended.</param>
public sealed record AnalyticsThermalState(int MinimumThermalState, int MaximumThermalState, int ThermalStateAtSessionStart, int ThermalStateAtSessionEnd) : ICodecProvider<AnalyticsThermalState>
{
    /// <inheritdoc />
    public static ICodec<AnalyticsThermalState> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.MinimumThermalState,
        Codecs.VarInt,
        static value => value.MaximumThermalState,
        Codecs.VarInt,
        static value => value.ThermalStateAtSessionStart,
        Codecs.VarInt,
        static value => value.ThermalStateAtSessionEnd,
        static (minimumThermalState, maximumThermalState, thermalStateAtSessionStart, thermalStateAtSessionEnd) => new AnalyticsThermalState(minimumThermalState,
            maximumThermalState,
            thermalStateAtSessionStart,
            thermalStateAtSessionEnd));
}
