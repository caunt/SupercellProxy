using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Starts a building mastery level-up (execute 0x1004bb0c4): native pays the next level's coins and runs a level-up job; the level rises when
/// the job's countdown ends or the client finishes it with diamonds.
/// </summary>
/// <param name="BuildingGlobalId">The building data id.</param>
public sealed record BuyBuildingMasteryCommand(int BuildingGlobalId) : CodecCommand<BuyBuildingMasteryCommand>, ICommandCodecProvider<BuyBuildingMasteryCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyBuildingMasteryCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.BuildingGlobalId,
            static buildingGlobalId => new BuyBuildingMasteryCommand(buildingGlobalId)),
        CommandLayout.MetadataFirst);
}
