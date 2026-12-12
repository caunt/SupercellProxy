using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers;

/// <summary>Defines one chain reward and its prerequisites.</summary>
public sealed record ChainOfferStepDefinition
{
    /// <summary>Gets or sets the optional payment.</summary>
    /// <value>The purchase category of a paid step, or <see langword="null"/> for a free step.</value>
    public ChainOfferCostDefinition? Cost { get; init; }

    /// <summary>Gets or sets the step's requirements.</summary>
    /// <value>The step's time-since-start and farm-task requirements; empty by default.</value>
    public ImmutableArray<ChainOfferDependencyEntry> Dependencies { get; init; } = [];

    /// <summary>Gets or sets all reward groups granted by this step.</summary>
    /// <value>One group per reward of the step, each holding a primary reward and its fallbacks; empty by default.</value>
    public ImmutableArray<ChainOfferRewardGroup> Rewards { get; init; } = [];

    /// <summary>Gets or sets the dialogue played after the step is claimed.</summary>
    /// <value>The <c>DialogueAfterClaim</c> dialogue id from the offer's dialogue sequences; <see langword="null"/> when none is played.</value>
    [JsonPropertyName("DialogueAfterClaim")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DialogueAfterClaim { get; init; }

    /// <summary>Gets or sets the step's icon export.</summary>
    /// <value>The <c>IconExportName</c>, such as <c>nh_derby_task_car_order</c>; <see langword="null"/> when the step uses its reward icon.</value>
    [JsonPropertyName("IconExportName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconExportName { get; init; }

    /// <summary>Gets or sets the file the step icon is exported from.</summary>
    /// <value>The <c>IconFileName</c>, such as <c>sc/icons.sc</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("IconFileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconFileName { get; init; }

    /// <summary>Gets or sets the image the Supercell Store shows for the step.</summary>
    /// <value>The <c>SupercellStoreImage</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("SupercellStoreImage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? SupercellStoreImage { get; init; }
}
