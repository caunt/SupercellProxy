using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>Swaps two waiting products in a production building's queue; native requires the queue reordering feature, two different slots after the one in production, and the named products still in those slots.</summary>
/// <param name="FirstProductGlobalId">Data id of the product expected in <paramref name="FirstSlotIndex"/>.</param>
/// <param name="SecondSlotIndex">Queue index of the second swapped slot, 1 or more.</param>
/// <param name="BuildingObjectGlobalId">Game object id of the production building.</param>
/// <param name="SecondProductGlobalId">Data id of the product expected in <paramref name="SecondSlotIndex"/>.</param>
/// <param name="FirstSlotIndex">Queue index of the first swapped slot, 1 or more.</param>
public sealed record ReorderProductionQueueCommand(int FirstProductGlobalId, int SecondSlotIndex, int BuildingObjectGlobalId, int SecondProductGlobalId, int FirstSlotIndex) : CodecCommand<ReorderProductionQueueCommand>, ICommandCodecProvider<ReorderProductionQueueCommand>
{
    /// <inheritdoc />
    public static CommandCodec<ReorderProductionQueueCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.FirstProductGlobalId,
            Codecs.VarInt,
            static command => command.SecondSlotIndex,
            Codecs.VarInt,
            static command => command.BuildingObjectGlobalId,
            Codecs.VarInt,
            static command => command.SecondProductGlobalId,
            Codecs.VarInt,
            static command => command.FirstSlotIndex,
            static (firstProductGlobalId, secondSlotIndex, buildingObjectGlobalId, secondProductGlobalId, firstSlotIndex) => new ReorderProductionQueueCommand(firstProductGlobalId,
                secondSlotIndex,
                buildingObjectGlobalId,
                secondProductGlobalId,
                firstSlotIndex)),
        CommandLayout.MetadataFirst);
}
