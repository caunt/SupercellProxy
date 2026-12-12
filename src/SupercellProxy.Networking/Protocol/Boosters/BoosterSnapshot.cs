using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Timing;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>
/// Represents decoded <c language="csharp">BoosterSnapshot</c> home data.
/// </summary>
public sealed record BoosterSnapshot
{
    /// <summary>
    /// Gets or sets the global id of the booster type in the boosters table.
    /// </summary>
    /// <value>The booster data global id saved as <c>LogicBoosterDataGlobalID</c>; it decides the booster's effect type and target.</value>
    [JsonPropertyName("LogicBoosterDataGlobalID")]
    public int BoosterDataGlobalId { get; init; }

    /// <summary>Gets or sets the retained game mode the booster is active in.</summary>
    /// <value>The native game mode the booster works in, such as 1 for the own farm, 4 for the fishing area or 6 for the own town; 1 by default.</value>
    public int GameMode { get; init; } = 1;

    /// <summary>Gets or sets the production duration retained when this booster was attached.</summary>
    /// <value>The production's remaining time in seconds when the booster was attached to it; 0 for boosters not attached to a production.</value>
    public int ProductionTime { get; init; }

    /// <summary>Gets or sets the production duration after applying the attached booster.</summary>
    /// <value>The shortened remaining time in seconds; the difference from <see cref="ProductionTime"/> is the time the booster already covers.</value>
    public int ReducedProductionTime { get; init; }

    /// <summary>
    /// Gets or sets the countdown until the booster wears off.
    /// </summary>
    /// <value>The remaining duration timer of the booster.</value>
    public TimerSnapshot Timer { get; init; }

    /// <summary>Gets or sets the remaining time the booster shows outside its own game mode.</summary>
    /// <value>Seconds saved as <c>VisibleTimer</c>; native saves it only for boosters of a game mode other than the own farm, so <see langword="null"/> otherwise.</value>
    [JsonPropertyName("VisibleTimer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? VisibleTimer { get; init; }

    /// <summary>Gets or sets a value indicating whether the booster came from the Farm Pass.</summary>
    /// <value><see langword="true"/> for a Farm Pass booster, saved as <c>IsFarmPassBooster</c>; native saves it only when set, so <see langword="null"/> means not set.</value>
    [JsonPropertyName("IsFarmPassBooster")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsFarmPassBooster { get; init; }

    /// <summary>Gets or sets a value indicating whether the player paid diamonds to switch the booster on.</summary>
    /// <value><see langword="true"/> when diamonds were used, saved as <c>UsedDiamondsToActivate</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("UsedDiamondsToActivate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UsedDiamondsToActivate { get; init; }
}
