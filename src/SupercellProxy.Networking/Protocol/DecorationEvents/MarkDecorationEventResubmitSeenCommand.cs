using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DecorationEvents;

/// <summary>Marks the decoration event's resubmit notice seen (native execute 0x1004c6bb0).</summary>
public sealed record MarkDecorationEventResubmitSeenCommand : CodecCommand<MarkDecorationEventResubmitSeenCommand>, ICommandCodecProvider<MarkDecorationEventResubmitSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkDecorationEventResubmitSeenCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new MarkDecorationEventResubmitSeenCommand()));
}
