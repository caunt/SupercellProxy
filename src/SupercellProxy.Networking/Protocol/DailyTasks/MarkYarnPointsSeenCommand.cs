using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Marks the current daily-task yarn points as seen (native execute 0x1004c002c).</summary>
public sealed record MarkYarnPointsSeenCommand : CodecCommand<MarkYarnPointsSeenCommand>, ICommandCodecProvider<MarkYarnPointsSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkYarnPointsSeenCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new MarkYarnPointsSeenCommand()));
}
