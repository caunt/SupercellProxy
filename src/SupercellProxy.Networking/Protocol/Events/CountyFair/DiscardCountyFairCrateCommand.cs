using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// Trashes a County Fair crate (execute 0x1004be75c): the crate keeps its goods and stays on the board until its trash cooldown ends, when
/// the fair replaces it. Native refuses it for a fair that is not running (1) or has no state (2), a crate outside the board (3, 4), a crate
/// already trashed (5) and without a cooldown in the event document (6).
/// </summary>
/// <param name="CrateIndex">The crate's position on the board (native field +0x28).</param>
/// <param name="EventId">The County Fair's live event id (native field +0x24).</param>
public sealed record DiscardCountyFairCrateCommand(int CrateIndex, int EventId)
    : CodecCommand<DiscardCountyFairCrateCommand>, ICommandCodecProvider<DiscardCountyFairCrateCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DiscardCountyFairCrateCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.CrateIndex,
            Codecs.VarInt,
            static command => command.EventId,
            static (crateIndex, eventId) => new DiscardCountyFairCrateCommand(crateIndex, eventId)),
        CommandLayout.MetadataFirst);
}
