using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Production.Mastery;

/// <summary>
/// Buys the rest of a building type's current mastery star with diamonds (execute 0x100498400): the clicked building's production counter takes
/// the hours still missing, priced by the star's diamond price for the share of the star left.
/// </summary>
/// <param name="BuildingGlobalId">The production building game object id.</param>
public sealed record CompleteBuildingMasteryStarCommand(int BuildingGlobalId) : CodecCommand<CompleteBuildingMasteryStarCommand>, ICommandCodecProvider<CompleteBuildingMasteryStarCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CompleteBuildingMasteryStarCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BuildingGlobalId,
        static buildingGlobalId => new CompleteBuildingMasteryStarCommand(buildingGlobalId)));
}
