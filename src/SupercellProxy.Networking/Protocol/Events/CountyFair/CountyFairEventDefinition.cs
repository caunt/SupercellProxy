using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>
/// The live event document of a County Fair (live event type 41, board event type 34; native parser 0x1005fd048): its keys sit at the root
/// of the event text.
/// </summary>
public sealed record CountyFairEventDefinition
{
    /// <summary>Gets or sets how many crates the board holds.</summary>
    /// <value>The <c>CrateAmount</c>.</value>
    [JsonPropertyName("CrateAmount")]
    public int CrateAmount { get; init; }

    /// <summary>Gets or sets the share of a crate's boat order value that becomes ribbons, in percent.</summary>
    /// <value>The <c>RibbonBoatValueConversionPercentage</c>.</value>
    [JsonPropertyName("RibbonBoatValueConversionPercentage")]
    public int RibbonBoatValueConversionPercentage { get; init; }

    /// <summary>Gets or sets the share of the day's boat order value that one crate is worth, in percent, before it is split over the crates.</summary>
    /// <value>The <c>BoatOrderValueConversionPercentage</c>.</value>
    [JsonPropertyName("BoatOrderValueConversionPercentage")]
    public int BoatOrderValueConversionPercentage { get; init; }

    /// <summary>Gets or sets a hard crate's order value as a share of a normal crate's, in percent; it also scales a hard crate's ribbon bounds.</summary>
    /// <value>The <c>HardCrateBoatOrderValueConversionPercentage</c>.</value>
    [JsonPropertyName("HardCrateBoatOrderValueConversionPercentage")]
    public int HardCrateBoatOrderValueConversionPercentage { get; init; }

    /// <summary>Gets or sets how long a trashed crate stays before it is replaced.</summary>
    /// <value>Minutes, saved as <c>CrateTrashCooldownMinutes</c>; 0 or less makes trashing refused.</value>
    [JsonPropertyName("CrateTrashCooldownMinutes")]
    public int CrateTrashCooldownMinutes { get; init; }

    /// <summary>Gets or sets the instant price of a whole trash cooldown.</summary>
    /// <value>Diamonds, saved as <c>CrateTrashCooldownSpeedUpDiamondCost</c>, prorated by the time left.</value>
    [JsonPropertyName("CrateTrashCooldownSpeedUpDiamondCost")]
    public int CrateTrashCooldownSpeedUpDiamondCost { get; init; }

    /// <summary>Gets or sets the chance that a new crate is hard, in percent.</summary>
    /// <value>The <c>HardCrateSpawnProbability</c>.</value>
    [JsonPropertyName("HardCrateSpawnProbability")]
    public int HardCrateSpawnProbability { get; init; }

    /// <summary>Gets or sets how many hard crates the board may hold at once.</summary>
    /// <value>The <c>MaxHardCratesOnBoard</c>.</value>
    [JsonPropertyName("MaxHardCratesOnBoard")]
    public int MaximumHardCratesOnBoard { get; init; }

    /// <summary>Gets or sets the ribbon thresholds of a day's rewards.</summary>
    /// <value>The <c>RewardRibbonThresholds</c>, one per reward, in ascending order.</value>
    [JsonPropertyName("RewardRibbonThresholds")]
    public ImmutableArray<int> RewardRibbonThresholds { get; init; } = [];

    /// <summary>Gets or sets the fewest ribbons a crate gives.</summary>
    /// <value>The <c>MinCrateRibbons</c>.</value>
    [JsonPropertyName("MinCrateRibbons")]
    public int MinimumCrateRibbons { get; init; }

    /// <summary>Gets or sets the most ribbons a crate gives.</summary>
    /// <value>The <c>MaxCrateRibbons</c>.</value>
    [JsonPropertyName("MaxCrateRibbons")]
    public int MaximumCrateRibbons { get; init; }

    /// <summary>Gets or sets the ribbons a day needs to count for the streak.</summary>
    /// <value>The <c>DailyStreakRibbonRequirement</c>.</value>
    [JsonPropertyName("DailyStreakRibbonRequirement")]
    public int DailyStreakRibbonRequirement { get; init; }

    /// <summary>Gets or sets the diamond cost of buying back each missed day.</summary>
    /// <value>The <c>DailyStreakDiamondCost</c>, indexed by the day; the last entry covers later days.</value>
    [JsonPropertyName("DailyStreakDiamondCost")]
    public ImmutableArray<int> DailyStreakDiamondCost { get; init; } = [];

    /// <summary>Gets or sets the rewards for a complete streak.</summary>
    /// <value>The <c>DailyStreakFinalRewards</c> list; native accepts 0, 1 or 3 entries.</value>
    [JsonPropertyName("DailyStreakFinalRewards")]
    public ImmutableArray<CountyFairFinalRewardDefinition> DailyStreakFinalRewards { get; init; } = [];

    /// <summary>Gets or sets the lucky bonus settings.</summary>
    /// <value>The <c>LuckyBonus</c> object; <see langword="null"/> when the document has none.</value>
    [JsonPropertyName("LuckyBonus")]
    public CountyFairLuckyBonusDefinition? LuckyBonus { get; init; }
}
