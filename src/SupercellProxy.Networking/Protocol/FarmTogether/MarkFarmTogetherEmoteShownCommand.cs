using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether;

/// <summary>Records that a teammate's Farm Together emote has been shown, so it is not shown again; native keeps the newest timestamp per sender and at most 16 senders.</summary>
/// <param name="SenderAccountId">Account id of the teammate who sent the emote, as one 64-bit number.</param>
/// <param name="Timestamp">Time the emote was sent; native ignores it unless it is newer than the one stored for the sender.</param>
/// <param name="EventId">Live event id of the Farm Together event; native refuses an id that is not a running event of type 52 (Farm Together).</param>
public sealed record MarkFarmTogetherEmoteShownCommand(long SenderAccountId, long Timestamp, int EventId) : CodecCommand<MarkFarmTogetherEmoteShownCommand>, ICommandCodecProvider<MarkFarmTogetherEmoteShownCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkFarmTogetherEmoteShownCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarLong,
            static command => command.SenderAccountId,
            Codecs.VarLong,
            static command => command.Timestamp,
            Codecs.VarInt,
            static command => command.EventId,
            static (senderAccountId, timestamp, eventId) => new MarkFarmTogetherEmoteShownCommand(senderAccountId,
                timestamp,
                eventId)),
        CommandLayout.MetadataFirst);
}
