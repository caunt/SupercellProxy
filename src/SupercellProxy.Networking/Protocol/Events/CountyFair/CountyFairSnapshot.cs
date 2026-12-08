using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.BonusRounds;

namespace SupercellProxy.Networking.Protocol.Events.CountyFair;

/// <summary>A County Fair's saved state inside its board entry (native LogicCountyFair, load 0x1005fb3c4, JSON "countyFair").</summary>
public sealed record CountyFairSnapshot
{
    /// <summary>Gets or sets whether the player has opened this County Fair.</summary>
    /// <value><see langword="true"/> if the fair was marked opened for the event; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("openedByPlayer")]
    public bool OpenedByPlayer { get; init; }

    /// <summary>Gets or sets the crates on the board, trashed ones included.</summary>
    /// <value>The <c>crates</c> list.</value>
    [JsonPropertyName("crates")]
    public ImmutableArray<CountyFairCrateSnapshot> Crates { get; init; } = [];

    /// <summary>Gets or sets one entry per event day.</summary>
    /// <value>The <c>rewards</c> list, indexed by day.</value>
    [JsonPropertyName("rewards")]
    public ImmutableArray<CountyFairDaySnapshot> Days { get; init; } = [];

    /// <summary>Gets or sets the rewards for completing the daily streak.</summary>
    /// <value>Data global ids from <c>dailyStreakFinalRewards</c>.</value>
    [JsonPropertyName("dailyStreakFinalRewards")]
    public ImmutableArray<int> DailyStreakFinalRewards { get; init; } = [];

    /// <summary>Gets or sets the amounts of the streak rewards.</summary>
    /// <value>The <c>dailyStreakFinalRewardAmounts</c>, one per reward.</value>
    [JsonPropertyName("dailyStreakFinalRewardAmounts")]
    public ImmutableArray<int> DailyStreakFinalRewardAmounts { get; init; } = [];

    /// <summary>Gets or sets which days counted for the streak.</summary>
    /// <value>The <c>dailyStreak</c> list, 1 for a counted day.</value>
    [JsonPropertyName("dailyStreak")]
    public ImmutableArray<int> DailyStreak { get; init; } = [];

    /// <summary>Gets or sets the goods already offered today.</summary>
    /// <value>Goods global ids from <c>crateDataHistory</c>.</value>
    [JsonPropertyName("crateDataHistory")]
    public ImmutableArray<int> CrateDataHistory { get; init; } = [];

    /// <summary>Gets or sets the ribbons earned today.</summary>
    /// <value>The <c>ribbons</c>.</value>
    [JsonPropertyName("ribbons")]
    public int Ribbons { get; init; }

    /// <summary>Gets or sets the lucky bonus tickets not yet used.</summary>
    /// <value>The <c>luckyBonusTickets</c>.</value>
    [JsonPropertyName("luckyBonusTickets")]
    public int LuckyBonusTickets { get; init; }

    /// <summary>Gets or sets the current event day.</summary>
    /// <value>The <c>currentDayIndex</c>.</value>
    [JsonPropertyName("currentDayIndex")]
    public int CurrentDayIndex { get; init; }

    /// <summary>Gets or sets how many lucky bonus tickets were used.</summary>
    /// <value>The <c>luckyBonusTicketsUsed</c>.</value>
    [JsonPropertyName("luckyBonusTicketsUsed")]
    public int LuckyBonusTicketsUsed { get; init; }

    /// <summary>Gets or sets today's order value of a crate.</summary>
    /// <value>The <c>crateOrderValue</c>.</value>
    [JsonPropertyName("crateOrderValue")]
    public int CrateOrderValue { get; init; }

    /// <summary>Gets or sets today's order value of a hard crate.</summary>
    /// <value>The <c>hardCrateOrderValue</c>.</value>
    [JsonPropertyName("hardCrateOrderValue")]
    public int HardCrateOrderValue { get; init; }

    /// <summary>Gets or sets how many lucky crates may stand on the board today.</summary>
    /// <value>The <c>maxVisibleLuckyBonusCratesOnBoard</c>.</value>
    [JsonPropertyName("maxVisibleLuckyBonusCratesOnBoard")]
    public int MaximumVisibleLuckyBonusCratesOnBoard { get; init; }

    /// <summary>Gets or sets how many lucky crates the day may give.</summary>
    /// <value>The <c>maxVisibleLuckyBonusRewardsTotal</c>.</value>
    [JsonPropertyName("maxVisibleLuckyBonusRewardsTotal")]
    public int MaximumVisibleLuckyBonusRewardsTotal { get; init; }

    /// <summary>Gets or sets how many lucky crates were filled today.</summary>
    /// <value>The <c>visibleLuckyBonusCratesCompleted</c>.</value>
    [JsonPropertyName("visibleLuckyBonusCratesCompleted")]
    public int VisibleLuckyBonusCratesCompleted { get; init; }

    /// <summary>Gets or sets how many hidden lucky tickets the day may give.</summary>
    /// <value>The <c>maxHiddenLuckyBonusRewardsTotal</c>.</value>
    [JsonPropertyName("maxHiddenLuckyBonusRewardsTotal")]
    public int MaximumHiddenLuckyBonusRewardsTotal { get; init; }

    /// <summary>Gets or sets how many hidden lucky tickets were given today.</summary>
    /// <value>The <c>hiddenLuckyBonusCratesCompleted</c>.</value>
    [JsonPropertyName("hiddenLuckyBonusCratesCompleted")]
    public int HiddenLuckyBonusCratesCompleted { get; init; }

    /// <summary>Gets or sets the chance of a hidden lucky ticket, in percent.</summary>
    /// <value>The <c>hiddenLuckyBonusRewardProbability</c>.</value>
    [JsonPropertyName("hiddenLuckyBonusRewardProbability")]
    public int HiddenLuckyBonusRewardProbability { get; init; }

    /// <summary>Gets or sets the ribbons earned over the event.</summary>
    /// <value>The <c>totalRibbons</c>.</value>
    [JsonPropertyName("totalRibbons")]
    public int TotalRibbons { get; init; }

    /// <summary>Gets or sets the crates filled over the event.</summary>
    /// <value>The <c>totalCrates</c>.</value>
    [JsonPropertyName("totalCrates")]
    public int TotalCrates { get; init; }

    /// <summary>Gets or sets the experience earned from crates over the event.</summary>
    /// <value>The <c>totalExp</c>.</value>
    [JsonPropertyName("totalExp")]
    public int TotalExperience { get; init; }

    /// <summary>Gets or sets the coins earned from crates over the event.</summary>
    /// <value>The <c>totalCash</c>.</value>
    [JsonPropertyName("totalCash")]
    public int TotalCash { get; init; }

    /// <summary>Gets or sets the lucky bonus tickets earned over the event.</summary>
    /// <value>The <c>totalLuckyBonusTickets</c>.</value>
    [JsonPropertyName("totalLuckyBonusTickets")]
    public int TotalLuckyBonusTickets { get; init; }

    /// <summary>Gets or sets the streak button's state.</summary>
    /// <value>The <c>streakButtonState</c>: bit 0 set at each day start, bit 1 while a paid revive is available.</value>
    [JsonPropertyName("streakButtonState")]
    public int StreakButtonState { get; init; }

    /// <summary>Gets or sets the fair's private generator state.</summary>
    /// <value>The <c>randomSeed</c>.</value>
    [JsonPropertyName("randomSeed")]
    public int RandomSeed { get; init; }

    /// <summary>Gets or sets the lucky bonus rounds.</summary>
    /// <value>The <c>bonusRoundManager</c> object; <see langword="null"/> when the save has none.</value>
    [JsonPropertyName("bonusRoundManager")]
    public BonusRoundManagerSnapshot? BonusRoundManager { get; init; }
}
