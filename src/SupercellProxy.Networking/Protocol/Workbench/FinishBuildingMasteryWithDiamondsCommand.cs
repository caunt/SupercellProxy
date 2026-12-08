using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Finishes the running mastery level-up at once (execute 0x1004ba848): while its countdown runs native charges the instant price in diamonds,
/// then raises the building's mastery level.
/// </summary>
/// <param name="BuildingGlobalId">The building data id.</param>
public sealed record FinishBuildingMasteryWithDiamondsCommand(int BuildingGlobalId) : CodecCommand<FinishBuildingMasteryWithDiamondsCommand>, ICommandCodecProvider<FinishBuildingMasteryWithDiamondsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FinishBuildingMasteryWithDiamondsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.BuildingGlobalId,
            static buildingGlobalId => new FinishBuildingMasteryWithDiamondsCommand(buildingGlobalId)),
        CommandLayout.MetadataFirst);
}
