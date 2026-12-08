using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Board;

/// <summary>Marks a board event's end animation as shown; it grants nothing (native execute 0x10048cad0).</summary>
/// <param name="EventId">The board event id.</param>
public sealed record MarkEventEndAnimationShownCommand(int EventId) : CodecCommand<MarkEventEndAnimationShownCommand>, ICommandCodecProvider<MarkEventEndAnimationShownCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkEventEndAnimationShownCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.EventId,
        static eventId => new MarkEventEndAnimationShownCommand(eventId)));
}
