using SupercellProxy.Networking.Protocol.Timing;

namespace SupercellProxy.Networking.Protocol.Production;

/// <summary>A workbench job (native job, load 0x1006b7eec): a building mastery level-up or a perk build with its countdown.</summary>
public sealed record WorkbenchJobSnapshot
{
    /// <summary>Gets or sets the building the job is for.</summary>
    /// <value>The building data's global id, saved as <c>BuildingGlobalId</c>.</value>
    public int BuildingGlobalId { get; init; }

    /// <summary>Gets or sets the kind of job.</summary>
    /// <value>The <c>JobType</c>: 1 for a mastery level-up, 2 for a perk build.</value>
    public int JobType { get; init; }

    /// <summary>Gets or sets the perk being built.</summary>
    /// <value>The perk row's global id saved as <c>PerkType</c>; 0 for a level-up.</value>
    public int PerkType { get; init; }

    /// <summary>Gets or sets the mastery level the job works toward.</summary>
    /// <value>The <c>TargetLevel</c>: the new level of a level-up, or the perk's level for a perk build.</value>
    public int TargetLevel { get; init; }

    /// <summary>Gets or sets the job's countdown.</summary>
    /// <value>The saved <c>Timer</c>.</value>
    public TimerSnapshot Timer { get; init; }
}
