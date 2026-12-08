using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Resolves a broken daily-task streak (native execute 0x1004bf974): 1 refills the missed days with diamonds, 2 starts the streak over.</summary>
/// <param name="Choice">The choice: 1 refills the missed days with diamonds, 2 starts over; native refuses any other value.</param>
public sealed record ResolveDailyStreakCommand(int Choice) : CodecCommand<ResolveDailyStreakCommand>, ICommandCodecProvider<ResolveDailyStreakCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ResolveDailyStreakCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Choice,
            static choice => new ResolveDailyStreakCommand(choice)),
        CommandLayout.MetadataFirst);
}
