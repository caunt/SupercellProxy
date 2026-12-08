using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Wrapped;

/// <summary>
/// Claims the Hay Day Wrapped rewards of the player's archetype (execute 0x1004c90c4): native grants every reward the event document lists
/// for the archetype, once per event.
/// </summary>
/// <param name="Archetype">The player's Wrapped archetype, up to 64 characters (native field +0x28).</param>
/// <param name="EventId">The Hay Day Wrapped live event id (native field +0x24).</param>
public sealed record ReportHayDayWrappedCommand(string? Archetype, int EventId) : CodecCommand<ReportHayDayWrappedCommand>, ICommandCodecProvider<ReportHayDayWrappedCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ReportHayDayWrappedCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.OptionalUtf8String,
            static command => command.Archetype,
            Codecs.VarInt,
            static command => command.EventId,
            static (archetype, eventId) => new ReportHayDayWrappedCommand(archetype, eventId)),
        CommandLayout.MetadataFirst);
}
