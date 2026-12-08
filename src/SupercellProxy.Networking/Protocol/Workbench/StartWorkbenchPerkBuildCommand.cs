using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>Starts building a workbench perk, paying its coin or diamond price.</summary>
/// <param name="WorkbenchObjectGlobalId">Game object id of the workbench.</param>
/// <param name="PerkGlobalId">Global id of the perk to build.</param>
/// <param name="Price">The expected price.</param>
public sealed record StartWorkbenchPerkBuildCommand(int WorkbenchObjectGlobalId, int PerkGlobalId, int Price) : CodecCommand<StartWorkbenchPerkBuildCommand>, ICommandCodecProvider<StartWorkbenchPerkBuildCommand>
{
    /// <inheritdoc />
    public static CommandCodec<StartWorkbenchPerkBuildCommand> Codec { get; } = Codecs.Command(Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
                static command => command.WorkbenchObjectGlobalId,
                Codecs.VarInt,
                static command => command.PerkGlobalId,
                Codecs.VarInt,
                static command => command.Price,
                static (workbenchObjectGlobalId, perkGlobalId, price) => new StartWorkbenchPerkBuildCommand(workbenchObjectGlobalId,
                    perkGlobalId,
                    price)),
            new ReleaseLayout<StartWorkbenchPerkBuildCommand>(Release17499.Version,
                Codecs.Composite(Codecs.VarInt,
                    static command => command.Price,
                    Codecs.VarInt,
                    static command => command.WorkbenchObjectGlobalId,
                    Codecs.VarInt,
                    static command => command.PerkGlobalId,
                    static (price, workbenchObjectGlobalId, perkGlobalId) => new StartWorkbenchPerkBuildCommand(workbenchObjectGlobalId,
                        perkGlobalId,
                        price)))),
        CommandLayout.MetadataFirst);
}
