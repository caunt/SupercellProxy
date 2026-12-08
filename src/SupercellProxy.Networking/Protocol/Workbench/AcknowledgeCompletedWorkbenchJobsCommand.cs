using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Workbench;

/// <summary>
/// Acknowledges a building's finished perk builds (execute 0x10047dad8): native creates the building's mastery entry at level 1 when it has none,
/// then drops the building's completed perk jobs.
/// </summary>
/// <param name="BuildingGlobalId">Data id of the production building (native field +0x28).</param>
public sealed record AcknowledgeCompletedWorkbenchJobsCommand(int BuildingGlobalId)
    : CodecCommand<AcknowledgeCompletedWorkbenchJobsCommand>, ICommandCodecProvider<AcknowledgeCompletedWorkbenchJobsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<AcknowledgeCompletedWorkbenchJobsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.BuildingGlobalId,
            static buildingGlobalId => new AcknowledgeCompletedWorkbenchJobsCommand(buildingGlobalId)),
        CommandLayout.MetadataFirst);
}
