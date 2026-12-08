using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Reports that the streak refill price was shown; native only records it for analytics (execute 0x1004bfb90).</summary>
public sealed record ShowDailyStreakRefillCostCommand : CodecCommand<ShowDailyStreakRefillCostCommand>, ICommandCodecProvider<ShowDailyStreakRefillCostCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ShowDailyStreakRefillCostCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ShowDailyStreakRefillCostCommand()));
}
