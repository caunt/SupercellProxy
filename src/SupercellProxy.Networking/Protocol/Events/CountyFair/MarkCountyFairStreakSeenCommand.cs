using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// Clears the County Fair streak button's notice (execute 0x1004bf768); native refuses it without the fair (1), its state (2) or a notice to
/// clear (3).
/// </summary>
/// <param name="EventId">The County Fair's live event id (native field +0x24).</param>
public sealed record MarkCountyFairStreakSeenCommand(int EventId)
    : CodecCommand<MarkCountyFairStreakSeenCommand>, ICommandCodecProvider<MarkCountyFairStreakSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkCountyFairStreakSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.EventId,
            static eventId => new MarkCountyFairStreakSeenCommand(eventId)),
        CommandLayout.MetadataFirst);
}
