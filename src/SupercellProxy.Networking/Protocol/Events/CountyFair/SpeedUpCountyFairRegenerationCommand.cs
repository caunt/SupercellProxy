using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// Ends a trashed County Fair crate's cooldown at once for diamonds (execute 0x1004bf21c), priced against the time left; the fair then
/// replaces the crate.
/// </summary>
/// <param name="CrateIndex">The trashed crate's position on the board (native field +0x28).</param>
/// <param name="EventId">The County Fair's live event id (native field +0x24).</param>
public sealed record SpeedUpCountyFairRegenerationCommand(int CrateIndex, int EventId)
    : CodecCommand<SpeedUpCountyFairRegenerationCommand>, ICommandCodecProvider<SpeedUpCountyFairRegenerationCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SpeedUpCountyFairRegenerationCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.CrateIndex,
            Codecs.VarInt,
            static command => command.EventId,
            static (crateIndex, eventId) => new SpeedUpCountyFairRegenerationCommand(crateIndex, eventId)),
        CommandLayout.MetadataFirst);
}
