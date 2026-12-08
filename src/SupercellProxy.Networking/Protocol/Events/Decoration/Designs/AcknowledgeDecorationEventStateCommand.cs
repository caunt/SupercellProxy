using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Designs;

/// <summary>Acknowledges the decoration event's current event and phase, refreshing them first (native execute 0x1004c74c8).</summary>
public sealed record AcknowledgeDecorationEventStateCommand : CodecCommand<AcknowledgeDecorationEventStateCommand>, ICommandCodecProvider<AcknowledgeDecorationEventStateCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AcknowledgeDecorationEventStateCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new AcknowledgeDecorationEventStateCommand()));
}
