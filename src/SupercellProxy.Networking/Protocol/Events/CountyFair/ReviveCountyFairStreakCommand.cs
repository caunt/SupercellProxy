using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// Buys back the County Fair streak days missed so far (execute 0x1004bef64): native charges each missed past day's diamond cost, marks those
/// days, and pays the streak's final rewards when every day is then marked.
/// </summary>
/// <param name="EventId">The County Fair's live event id (native field +0x24).</param>
public sealed record ReviveCountyFairStreakCommand(int EventId)
    : CodecCommand<ReviveCountyFairStreakCommand>, ICommandCodecProvider<ReviveCountyFairStreakCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ReviveCountyFairStreakCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.EventId,
            static eventId => new ReviveCountyFairStreakCommand(eventId)),
        CommandLayout.MetadataFirst);
}
