using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>How the visitors' quests are handed out: the seed, the daily counts and the quest mix.</summary>
public sealed record PeopleQuestManagerSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the seed the quests are drawn from.</summary>
    /// <value>The seed saved as <c>randomSeed</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("randomSeed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RandomSeed { get; init; }

    /// <summary>Gets or sets how many quests have been created.</summary>
    /// <value>The count saved as <c>createdQuestCount</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("createdQuestCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CreatedQuestCount { get; init; }

    /// <summary>Gets or sets how many quests have been created today.</summary>
    /// <value>The count saved as <c>dailyQuestCount</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("dailyQuestCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DailyQuestCount { get; init; }

    /// <summary>Gets or sets the treasure handed out today.</summary>
    /// <value>The total saved as <c>dailyTreasuredTotal</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("dailyTreasuredTotal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DailyTreasureTotal { get; init; }

    /// <summary>Gets or sets the day the daily counts belong to.</summary>
    /// <value>A day index saved as <c>dayIndex</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("dayIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DayIndex { get; init; }

    /// <summary>Gets or sets the quest tutorials the player has seen.</summary>
    /// <value>Tutorial numbers saved as <c>shownTutorials</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("shownTutorials")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? ShownTutorials { get; init; }

    /// <summary>Gets or sets the mix of quest kinds still to hand out.</summary>
    /// <value>One count per kind, saved as <c>questDistribution</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("questDistribution")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? QuestDistribution { get; init; }

    /// <summary>Gets or sets how often each reward has been handed out by quests.</summary>
    /// <value>One entry per reward, saved as <c>rewardUses</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("rewardUses")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<PeopleQuestRewardUseSnapshot>? RewardUses { get; init; }
}
