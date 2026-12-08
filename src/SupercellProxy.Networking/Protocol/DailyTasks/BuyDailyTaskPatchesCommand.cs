using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Buys daily-task patches with diamonds (native execute 0x1004c00f8), up to the configured patch limit.</summary>
/// <param name="Count">How many patches to buy.</param>
public sealed record BuyDailyTaskPatchesCommand(int Count) : CodecCommand<BuyDailyTaskPatchesCommand>, ICommandCodecProvider<BuyDailyTaskPatchesCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyDailyTaskPatchesCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Count,
            static count => new BuyDailyTaskPatchesCommand(count)),
        CommandLayout.MetadataFirst);
}
