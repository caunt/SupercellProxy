using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>Assigns a perk material to a workbench building mastery.</summary>
/// <param name="WorkbenchObjectGlobalId">Game object id of the workbench.</param>
/// <param name="MaterialGlobalId">Global id of the perk material being assigned.</param>
/// <param name="PerkGlobalId">Global id of the perk the material goes into.</param>
/// <param name="UnknownBoolean0">A flag release 1.74.99 sends first; its meaning is not identified.</param>
public sealed record AssignWorkbenchPerkCommand(int WorkbenchObjectGlobalId, int MaterialGlobalId, int PerkGlobalId, bool UnknownBoolean0 = false) : CodecCommand<AssignWorkbenchPerkCommand>, ICommandCodecProvider<AssignWorkbenchPerkCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AssignWorkbenchPerkCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
                static command => command.WorkbenchObjectGlobalId,
                Codecs.VarInt,
                static command => command.MaterialGlobalId,
                Codecs.VarInt,
                static command => command.PerkGlobalId,
                static (workbenchObjectGlobalId, materialGlobalId, perkGlobalId) => new AssignWorkbenchPerkCommand(workbenchObjectGlobalId,
                    materialGlobalId,
                    perkGlobalId)),
            new ReleaseLayout<AssignWorkbenchPerkCommand>(Release17499.Version,
                Codecs.Composite(Codecs.Boolean,
                    static command => command.UnknownBoolean0,
                    Codecs.VarInt,
                    static command => command.MaterialGlobalId,
                    Codecs.VarInt,
                    static command => command.PerkGlobalId,
                    Codecs.VarInt,
                    static command => command.WorkbenchObjectGlobalId,
                    static (unknownBoolean0, materialGlobalId, perkGlobalId, workbenchObjectGlobalId) => new AssignWorkbenchPerkCommand(workbenchObjectGlobalId,
                        materialGlobalId,
                        perkGlobalId,
                        unknownBoolean0)))),
        CommandLayout.MetadataFirst);
}
