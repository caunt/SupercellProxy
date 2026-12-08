using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Starts building a perk of a building mastery level (execute 0x1004bb32c): native pays the perk's materials (less the perk's discount), coins
/// and diamonds, then runs a perk job that makes the perk active when its countdown ends. The first perk ever built must be Bakery's free
/// level-1 tutorial perk.
/// </summary>
/// <param name="PerkLevel">The mastery level whose perk is built, at most the building's level (native field +0x30).</param>
/// <param name="PerkIndex">The perk's position among that level's perks in the workbench buildings table (native field +0x34).</param>
/// <param name="BuildingGlobalId">Data id of the production building (native field +0x28).</param>
public sealed record StartWorkbenchPerkBuildCommand(int PerkLevel, int PerkIndex, int BuildingGlobalId)
    : CodecCommand<StartWorkbenchPerkBuildCommand>, ICommandCodecProvider<StartWorkbenchPerkBuildCommand>
{
    /// <inheritdoc />
    public static CommandCodec<StartWorkbenchPerkBuildCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
                static command => command.PerkIndex,
                Codecs.VarInt,
                static command => command.BuildingGlobalId,
                Codecs.VarInt,
                static command => command.PerkLevel,
                static (perkIndex, buildingGlobalId, perkLevel) => new StartWorkbenchPerkBuildCommand(perkLevel,
                    perkIndex,
                    buildingGlobalId)),
            new ReleaseLayout<StartWorkbenchPerkBuildCommand>(Release17499.Version,
                Codecs.Composite(Codecs.VarInt,
                    static command => command.PerkLevel,
                    Codecs.VarInt,
                    static command => command.PerkIndex,
                    Codecs.VarInt,
                    static command => command.BuildingGlobalId,
                    static (perkLevel, perkIndex, buildingGlobalId) => new StartWorkbenchPerkBuildCommand(perkLevel,
                        perkIndex,
                        buildingGlobalId)))),
        CommandLayout.MetadataFirst);
}
