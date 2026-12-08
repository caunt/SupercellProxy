using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Opens an earned daily-task box (native execute 0x1004bfc18): native draws the box and its reward from the shared generator.</summary>
public sealed record OpenDailyTaskBoxCommand : CodecCommand<OpenDailyTaskBoxCommand>, ICommandCodecProvider<OpenDailyTaskBoxCommand>
{
    /// <inheritdoc />
    public static CommandCodec<OpenDailyTaskBoxCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new OpenDailyTaskBoxCommand()));
}
