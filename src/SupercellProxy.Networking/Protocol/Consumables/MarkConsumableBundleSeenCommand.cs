using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>Records that the player has seen a consumable bundle in the supply shed shop; native adds it once to the seen bundle list.</summary>
/// <param name="BundleDataGlobalId">Data id of the consumable bundle row (consumable_bundles.csv) that was shown.</param>
public sealed record MarkConsumableBundleSeenCommand(int BundleDataGlobalId) : CodecCommand<MarkConsumableBundleSeenCommand>, ICommandCodecProvider<MarkConsumableBundleSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkConsumableBundleSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.BundleDataGlobalId,
            static bundleDataGlobalId => new MarkConsumableBundleSeenCommand(bundleDataGlobalId)),
        CommandLayout.MetadataFirst);
}
