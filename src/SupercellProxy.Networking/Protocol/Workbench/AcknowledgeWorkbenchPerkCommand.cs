using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Acknowledges a perk's markers on a building mastery level (execute 0x10047dc8c); nothing is assigned. Native checks the level lies between
/// 1 and the building's level count and lists the perk, then marks the perk's new-perk card dismissed or its notification cleared.
/// </summary>
/// <param name="PerkLevel">The mastery level holding the perk (native field +0x30).</param>
/// <param name="PerkGlobalId">Data id of the perk row (native field +0x38).</param>
/// <param name="BuildingGlobalId">Data id of the production building (native field +0x28).</param>
/// <param name="DismissesNewPerk">
/// Whether native marks the new-perk card dismissed (saved as <c>NewPerkDismissed</c>, needing the building and the perk enabled) instead of
/// clearing the notification (saved as <c>NotificationCleared</c>); release 1.74.99 added it.
/// </param>
public sealed record AcknowledgeWorkbenchPerkCommand(int PerkLevel, int PerkGlobalId, int BuildingGlobalId, bool DismissesNewPerk = false)
    : CodecCommand<AcknowledgeWorkbenchPerkCommand>, ICommandCodecProvider<AcknowledgeWorkbenchPerkCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AcknowledgeWorkbenchPerkCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
                static command => command.PerkLevel,
                Codecs.VarInt,
                static command => command.PerkGlobalId,
                Codecs.VarInt,
                static command => command.BuildingGlobalId,
                static (perkLevel, perkGlobalId, buildingGlobalId) => new AcknowledgeWorkbenchPerkCommand(perkLevel,
                    perkGlobalId,
                    buildingGlobalId)),
            new ReleaseLayout<AcknowledgeWorkbenchPerkCommand>(Release17499.Version,
                Codecs.Composite(Codecs.Boolean,
                    static command => command.DismissesNewPerk,
                    Codecs.VarInt,
                    static command => command.PerkGlobalId,
                    Codecs.VarInt,
                    static command => command.BuildingGlobalId,
                    Codecs.VarInt,
                    static command => command.PerkLevel,
                    static (dismissesNewPerk, perkGlobalId, buildingGlobalId, perkLevel) => new AcknowledgeWorkbenchPerkCommand(perkLevel,
                        perkGlobalId,
                        buildingGlobalId,
                        dismissesNewPerk)))),
        CommandLayout.MetadataFirst);
}
