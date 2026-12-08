using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmTogether;

/// <summary>Donates one unit of a product to the Farm Together basket; native removes it from storage, grants its experience and records it among the donated products.</summary>
/// <param name="ProductGlobalId">Data id of the donated good; native accepts only goods the current basket asks for.</param>
/// <param name="EventId">Live event id of the Farm Together event; native refuses an id that is not a running event of type 52 (Farm Together).</param>
public sealed record DonateFarmTogetherProductCommand(int ProductGlobalId, int EventId) : CodecCommand<DonateFarmTogetherProductCommand>, ICommandCodecProvider<DonateFarmTogetherProductCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DonateFarmTogetherProductCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ProductGlobalId,
            Codecs.VarInt,
            static command => command.EventId,
            static (productGlobalId, eventId) => new DonateFarmTogetherProductCommand(productGlobalId, eventId)),
        CommandLayout.MetadataFirst);
}
