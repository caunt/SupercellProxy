using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Assigns a perk to a production building's workbench mastery at one of its perk levels; native checks the level lies between 1 and the
/// building's highest perk level. From release 1.74.99 the command can instead only dismiss that slot's new-perk marker.
/// </summary>
/// <param name="PerkLevel">The building's perk level (slot) the perk goes into, 1 or more (native field +0x30).</param>
/// <param name="PerkGlobalId">Data id of the perk being assigned (native field +0x38).</param>
/// <param name="BuildingGlobalId">Data id of the production building whose workbench mastery receives the perk (native field +0x28).</param>
/// <param name="DismissesNewPerk">
/// Whether native only marks the slot's new-perk marker as dismissed (saved as <c>NewPerkDismissed</c>) instead of assigning the perk;
/// release 1.74.99 added it, and the new-perk card sends it set.
/// </param>
public sealed record AssignWorkbenchPerkCommand(int PerkLevel, int PerkGlobalId, int BuildingGlobalId, bool DismissesNewPerk = false)
    : CodecCommand<AssignWorkbenchPerkCommand>, ICommandCodecProvider<AssignWorkbenchPerkCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AssignWorkbenchPerkCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
                static command => command.PerkLevel,
                Codecs.VarInt,
                static command => command.PerkGlobalId,
                Codecs.VarInt,
                static command => command.BuildingGlobalId,
                static (perkLevel, perkGlobalId, buildingGlobalId) => new AssignWorkbenchPerkCommand(perkLevel,
                    perkGlobalId,
                    buildingGlobalId)),
            new ReleaseLayout<AssignWorkbenchPerkCommand>(Release17499.Version,
                Codecs.Composite(Codecs.Boolean,
                    static command => command.DismissesNewPerk,
                    Codecs.VarInt,
                    static command => command.PerkGlobalId,
                    Codecs.VarInt,
                    static command => command.BuildingGlobalId,
                    Codecs.VarInt,
                    static command => command.PerkLevel,
                    static (dismissesNewPerk, perkGlobalId, buildingGlobalId, perkLevel) => new AssignWorkbenchPerkCommand(perkLevel,
                        perkGlobalId,
                        buildingGlobalId,
                        dismissesNewPerk)))),
        CommandLayout.MetadataFirst);
}
