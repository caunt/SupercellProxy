using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DailyTasks;

/// <summary>Marks the daily and weekly streak tasks as seen (native execute 0x1004bfd88); nothing is rerolled and nothing is paid.</summary>
/// <param name="Past"><see langword="true"/> to mark the previous period's task lists; <see langword="false"/> for the current ones.</param>
public sealed record MarkDailyStreakTasksSeenCommand(bool Past) : CodecCommand<MarkDailyStreakTasksSeenCommand>, ICommandCodecProvider<MarkDailyStreakTasksSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkDailyStreakTasksSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
            static command => command.Past,
            static past => new MarkDailyStreakTasksSeenCommand(past)),
        CommandLayout.MetadataFirst);
}
