using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.ShopEvents.Offers;

/// <summary>
/// Forgets the targeted offer the client last showed (execute 0x10047d3e0; it was taken for closing Hay Day Wrapped): native refuses it when no
/// offer is remembered (1) and clears the id.
/// </summary>
public sealed record ClearLastTargetedOfferCommand : CodecCommand<ClearLastTargetedOfferCommand>, ICommandCodecProvider<ClearLastTargetedOfferCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ClearLastTargetedOfferCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new ClearLastTargetedOfferCommand()));
}
