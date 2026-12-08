using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>The workbench manager's save (native LogicWorkbenchManager, load 0x1006b87a8): building masteries, perks, the job and spending.</summary>
public sealed record WorkbenchSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the building mastery states.</summary>
    /// <value>One entry per production building type that has mastery progress; empty by default.</value>
    public ImmutableArray<WorkbenchBuildingSnapshot> BuildingStates { get; init; } = [];

    /// <summary>Gets or sets the pending queue-perk migration flag.</summary>
    /// <value><see langword="true"/> if the save marks the queue time-cut perk migration as not done; otherwise, <see langword="false"/>.</value>
    /// <remarks>The flag is carried through unchanged.</remarks>
    public bool QueuePerkTimeCutNotDone { get; init; }

    /// <summary>Gets or sets the job in progress.</summary>
    /// <value>The <c>JobsV2</c> list: native keeps at most one job and omits the key when there is none.</value>
    [JsonPropertyName("JobsV2")]
    public ImmutableArray<WorkbenchJobSnapshot> Jobs { get; init; } = [];

    /// <summary>Gets or sets the finished perk builds not yet acknowledged.</summary>
    /// <value>The <c>CompletedJobsV2</c> list; empty by default.</value>
    [JsonPropertyName("CompletedJobsV2")]
    public ImmutableArray<WorkbenchJobSnapshot> CompletedJobs { get; init; } = [];

    /// <summary>Gets or sets the coins spent on mastery and perks.</summary>
    /// <value>The <c>SpentCash</c> total.</value>
    public int SpentCash { get; init; }

    /// <summary>Gets or sets the diamonds spent on mastery and perks.</summary>
    /// <value>The <c>SpentDiamonds</c> total.</value>
    public int SpentDiamonds { get; init; }

    /// <summary>Gets or sets the materials spent on perks.</summary>
    /// <value>The <c>SpentResources</c> list, one entry per material; empty by default.</value>
    public ImmutableArray<WorkbenchSpentResourceSnapshot> SpentResources { get; init; } = [];

    /// <summary>Gets or sets whether the workbench video was watched.</summary>
    /// <value><see langword="true"/> if the save marks the video seen; otherwise, <see langword="false"/>.</value>
    public bool VideoSeen { get; init; }

    /// <summary>Gets or sets the perk discovery migration the save went through.</summary>
    /// <value>The <c>PerkDiscoveryMigrationVersion</c>.</value>
    public int PerkDiscoveryMigrationVersion { get; init; }
}
