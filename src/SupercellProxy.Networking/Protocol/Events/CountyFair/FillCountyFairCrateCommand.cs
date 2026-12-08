using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// Fills a County Fair crate with its goods (execute 0x1004beb98): native takes the goods, pays the crate's order coins and experience,
/// adds its ribbons (which can pay the day's rewards and mark the streak day), rolls a hidden lucky ticket, and replaces the crate.
/// </summary>
/// <param name="CrateIndex">The crate's position on the board (native field +0x28).</param>
/// <param name="EventId">The County Fair's live event id (native field +0x24).</param>
public sealed record FillCountyFairCrateCommand(int CrateIndex, int EventId)
    : CodecCommand<FillCountyFairCrateCommand>, ICommandCodecProvider<FillCountyFairCrateCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FillCountyFairCrateCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.CrateIndex,
            Codecs.VarInt,
            static command => command.EventId,
            static (crateIndex, eventId) => new FillCountyFairCrateCommand(crateIndex, eventId)),
        CommandLayout.MetadataFirst);
}
