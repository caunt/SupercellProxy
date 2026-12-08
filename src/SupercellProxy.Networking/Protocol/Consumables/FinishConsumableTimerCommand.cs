using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>Finishes a consumable's generation timer at once for diamonds; native prices the remaining time, spends the diamonds and completes the generation.</summary>
/// <param name="FromTooltip">Whether the player used the consumable tooltip on the HUD rather than the supply shed screen; it only changes the reported resource source.</param>
/// <param name="ConsumableGlobalId">Data id of the consumable row (consumable_boosters.csv) whose timer is finished.</param>
public sealed record FinishConsumableTimerCommand(bool FromTooltip, int ConsumableGlobalId) : CodecCommand<FinishConsumableTimerCommand>, ICommandCodecProvider<FinishConsumableTimerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FinishConsumableTimerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
            static command => command.FromTooltip,
            Codecs.VarInt,
            static command => command.ConsumableGlobalId,
            static (fromTooltip, consumableGlobalId) => new FinishConsumableTimerCommand(fromTooltip, consumableGlobalId)),
        CommandLayout.MetadataFirst);
}
