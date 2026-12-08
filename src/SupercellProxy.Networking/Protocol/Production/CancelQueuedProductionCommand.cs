using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>
/// Pays diamonds to cancel a production waiting in a building's queue (native execute 0x100478060): its ingredients come back and the price
/// rises with each cancellation until a cooldown of ProductionQueueCancelCooldownDays runs out.
/// </summary>
/// <param name="SlotIndex">Queue slot of the production to cancel; 0 is the one being made.</param>
/// <param name="BuildingObjectGlobalId">Game object id of the production building.</param>
public sealed record CancelQueuedProductionCommand(int SlotIndex, int BuildingObjectGlobalId) : CodecCommand<CancelQueuedProductionCommand>, ICommandCodecProvider<CancelQueuedProductionCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CancelQueuedProductionCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.SlotIndex,
            Codecs.VarInt,
            static command => command.BuildingObjectGlobalId,
            static (slotIndex, buildingObjectGlobalId) => new CancelQueuedProductionCommand(slotIndex, buildingObjectGlobalId)),
        CommandLayout.MetadataFirst);
}
