using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;
using SupercellProxy.Networking.Protocol.Timing;

namespace SupercellProxy.Networking.Protocol.Consumables;

/// <summary>One energy or consumable row's regeneration state in <see cref="EnergyManagerSnapshot"/>.</summary>
public sealed record EnergyStateSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the row the state belongs to.</summary>
    /// <value>The energy.csv or consumable_boosters.csv data id saved as <c>GlobalID</c>.</value>
    [JsonPropertyName("GlobalID")]
    public int DataGlobalId { get; init; }

    /// <summary>Gets or sets the regeneration timer.</summary>
    /// <value>
    /// The timer saved as <c>GenerationTimer</c> while the row regenerates (an empty object reads as a timer with no ticks left), or
    /// <see langword="null"/> while it does not run.
    /// </value>
    [JsonPropertyName("GenerationTimer")]
    public TimerSnapshot? GenerationTimer { get; init; }

    /// <summary>Gets or sets how many units the row generated since the player last looked at the supply chute.</summary>
    /// <value>The count saved as <c>GeneratedSinceSeenCount</c>.</value>
    [JsonPropertyName("GeneratedSinceSeenCount")]
    public int GeneratedSinceSeenCount { get; init; }
}
