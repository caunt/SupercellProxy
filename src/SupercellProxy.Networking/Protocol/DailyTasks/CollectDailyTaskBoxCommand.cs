using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Collects the reward of the opened daily-task box (native execute 0x1004bf894).</summary>
public sealed record CollectDailyTaskBoxCommand : CodecCommand<CollectDailyTaskBoxCommand>, ICommandCodecProvider<CollectDailyTaskBoxCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CollectDailyTaskBoxCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new CollectDailyTaskBoxCommand()));
}
