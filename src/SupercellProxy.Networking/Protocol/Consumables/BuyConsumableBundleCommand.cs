using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>Buys a consumable bundle with diamonds at its price-ladder price and adds its consumables to the supply shed; native checks the bundle purchase limit, storage room and the price.</summary>
/// <param name="Origin">Where the purchase was made: 0 is the supply shed shop and 1 an upsell offer, which needs the bundle to be available in upsells; any other value is refused.</param>
/// <param name="BundleDataGlobalId">Data id of the consumable bundle row (consumable_bundles.csv).</param>
public sealed record BuyConsumableBundleCommand(int Origin, int BundleDataGlobalId) : CodecCommand<BuyConsumableBundleCommand>, ICommandCodecProvider<BuyConsumableBundleCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyConsumableBundleCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.Origin,
            Codecs.VarInt,
            static command => command.BundleDataGlobalId,
            static (origin, bundleDataGlobalId) => new BuyConsumableBundleCommand(origin, bundleDataGlobalId)),
        CommandLayout.MetadataFirst);
}
