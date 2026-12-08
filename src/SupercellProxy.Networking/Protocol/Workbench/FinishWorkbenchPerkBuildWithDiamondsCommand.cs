using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Finishes the running perk build at once (execute 0x1004babf8): while its countdown runs native charges the instant price in diamonds, then
/// makes the perk active and keeps the job among the completed ones until the client acknowledges it.
/// </summary>
/// <param name="PerkIndex">The perk's position among its level's perks in the workbench buildings table (native field +0x34).</param>
/// <param name="BuildingGlobalId">Data id of the production building (native field +0x28).</param>
/// <param name="PerkLevel">The mastery level of the perk, matching the job's target level (native field +0x30).</param>
public sealed record FinishWorkbenchPerkBuildWithDiamondsCommand(int PerkIndex, int BuildingGlobalId, int PerkLevel)
    : CodecCommand<FinishWorkbenchPerkBuildWithDiamondsCommand>, ICommandCodecProvider<FinishWorkbenchPerkBuildWithDiamondsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FinishWorkbenchPerkBuildWithDiamondsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.PerkIndex,
            Codecs.VarInt,
            static command => command.BuildingGlobalId,
            Codecs.VarInt,
            static command => command.PerkLevel,
            static (perkIndex, buildingGlobalId, perkLevel) => new FinishWorkbenchPerkBuildWithDiamondsCommand(perkIndex,
                buildingGlobalId,
                perkLevel)),
        CommandLayout.MetadataFirst);
}
