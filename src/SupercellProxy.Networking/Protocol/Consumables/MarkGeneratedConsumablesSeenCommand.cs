using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>Resets the count of units a consumable generated since the player last looked at the supply chute, which hides the chute's new-items marker for it.</summary>
/// <param name="ConsumableDataGlobalId">Data id of the consumable row (consumable_boosters.csv) whose generated count is reset.</param>
public sealed record MarkGeneratedConsumablesSeenCommand(int ConsumableDataGlobalId) : CodecCommand<MarkGeneratedConsumablesSeenCommand>, ICommandCodecProvider<MarkGeneratedConsumablesSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkGeneratedConsumablesSeenCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ConsumableDataGlobalId,
            static consumableDataGlobalId => new MarkGeneratedConsumablesSeenCommand(consumableDataGlobalId)),
        CommandLayout.MetadataFirst);
}
