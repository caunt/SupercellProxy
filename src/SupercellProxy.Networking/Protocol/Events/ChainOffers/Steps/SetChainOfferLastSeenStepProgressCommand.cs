using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers.Steps;

/// <summary>Records the step progress the player last saw on a chain offer (native execute 0x100469df8).</summary>
/// <param name="Progress">The step progress the player saw.</param>
/// <param name="EventId">The chain offer event id.</param>
public sealed record SetChainOfferLastSeenStepProgressCommand(int Progress, int EventId) : CodecCommand<SetChainOfferLastSeenStepProgressCommand>, ICommandCodecProvider<SetChainOfferLastSeenStepProgressCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SetChainOfferLastSeenStepProgressCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Progress,
            Codecs.VarInt,
            static command => command.EventId,
            static (@progress, eventId) => new SetChainOfferLastSeenStepProgressCommand(progress, eventId)),
        CommandLayout.MetadataFirst);
}
