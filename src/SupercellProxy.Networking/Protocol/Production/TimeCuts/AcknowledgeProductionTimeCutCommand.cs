using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Production.TimeCuts;

/// <summary>Marks one of a production building's time cuts as shown on its first production (native execute 0x1004b2500).</summary>
/// <param name="TimeCutKind">Which cut: 1 the video speed-up, 2 the Queue perk cut, 3 the consumable cut.</param>
/// <param name="BuildingGlobalId">The production building object id.</param>
public sealed record AcknowledgeProductionTimeCutCommand(int TimeCutKind, int BuildingGlobalId) : CodecCommand<AcknowledgeProductionTimeCutCommand>, ICommandCodecProvider<AcknowledgeProductionTimeCutCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AcknowledgeProductionTimeCutCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.TimeCutKind,
            Codecs.VarInt,
            static command => command.BuildingGlobalId,
            static (timeCutKind, buildingGlobalId) => new AcknowledgeProductionTimeCutCommand(timeCutKind, buildingGlobalId)),
        CommandLayout.MetadataFirst);
}
